using Homework_03.Models;
using Homework_03.Models.ViewModels;
using ClosedXML.Excel;
using iTextSharp.text;
using iTextSharp.text.pdf;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Homework_03.Controllers
{
    public class ReportController : Controller
    {
        private readonly BikeStoreContext db = new BikeStoreContext();
        private readonly string archiveRel = "~/Reports/Archive/";

        public ReportController()
        {
            var path = System.Web.Hosting.HostingEnvironment.MapPath(archiveRel);
            if (!Directory.Exists(path)) Directory.CreateDirectory(path);
        }

        public async Task<ActionResult> Index(string reportType = "popular")
        {
            var vm = new ReportVM
            {
                ReportType = reportType,
                ArchivedDocuments = GetArchive()
            };

            switch (reportType)
            {
                case "popular":
                    vm.PopularProducts = await PopularProducts();
                    break;
                case "sales":
                    vm.SalesFrequency = await SalesFrequency();
                    break;
                case "customer":
                    vm.CustomerRanking = await CustomerRanking();
                    break;
            }

            vm.ArchiveWithMeta = await ArchiveWithDescriptions();
            return View(vm);
        }

        // ===== Data queries =====
        private async Task<IEnumerable<PopularProductReport>> PopularProducts()
        {
            return await db.OrderItems
                .GroupBy(oi => new { oi.Product.ProductName })
                .Select(g => new PopularProductReport
                {
                    ProductName = g.Key.ProductName,
                    OrderCount = g.Count(),
                    TotalRevenue = g.Sum(x => (x.ListPrice - (x.ListPrice * (x.Discount / 100m))) * x.Quantity)
                })
                .OrderByDescending(x => x.OrderCount)
                .Take(10)
                .ToListAsync();
        }

        private async Task<IEnumerable<SalesFrequencyReport>> SalesFrequency()
        {
            return await db.Orders
                .GroupBy(o => o.OrderDate)
                .Select(g => new SalesFrequencyReport
                {
                    OrderDate = g.Key,
                    TotalOrders = g.Count(),
                    TotalQuantity = g.SelectMany(x => x.OrderItems).Sum(x => (int?)x.Quantity) ?? 0,
                    TotalRevenue = g.SelectMany(x => x.OrderItems)
                        .Sum(oi => (oi.ListPrice - (oi.ListPrice * (oi.Discount / 100m))) * oi.Quantity)
                })
                .OrderBy(x => x.OrderDate)
                .Take(30)
                .ToListAsync();
        }

        private async Task<IEnumerable<CustomerRankingReport>> CustomerRanking()
        {
            return await db.Customers
                .Select(c => new CustomerRankingReport
                {
                    CustomerName = c.FirstName + " " + c.LastName,
                    Email = c.Email,
                    TotalOrders = c.Orders.Count(),
                    TotalQuantity = c.Orders.SelectMany(o => o.OrderItems).Sum(oi => (int?)oi.Quantity) ?? 0,
                    TotalSpent = c.Orders.SelectMany(o => o.OrderItems)
                        .Sum(oi => (oi.ListPrice - (oi.ListPrice * (oi.Discount / 100m))) * oi.Quantity)
                })
                .OrderByDescending(x => x.TotalSpent)
                .Take(10)
                .ToListAsync();
        }

        private IEnumerable<string> GetArchive()
        {
            var path = System.Web.Hosting.HostingEnvironment.MapPath(archiveRel);
            if (!Directory.Exists(path)) return Enumerable.Empty<string>();
            return Directory.GetFiles(path).Select(Path.GetFileName);
        }

        private async Task<List<ReportArchiveItem>> ArchiveWithDescriptions()
        {
            var rows = await db.ReportDescriptions
                               .OrderByDescending(r => r.CreatedAt)
                               .ToListAsync();              // materialise first

            var path = System.Web.Hosting.HostingEnvironment.MapPath(archiveRel);

            var list = rows.Select(r => new ReportArchiveItem
            {
                FileName = r.FileName,
                Description = r.Description ?? "",
                CreatedAt = r.CreatedAt
            })
                        .Where(x => System.IO.File.Exists(Path.Combine(path, x.FileName)))
                        .ToList();

            return list;
        }

    
     

        // ===== Export =====
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> Export(string reportType, string fileName, string exportType, string description)
        {
            if (string.IsNullOrWhiteSpace(fileName))
                fileName = $"{reportType}_{DateTime.Now:yyyyMMdd_HHmm}";

            var safeName = Path.GetFileNameWithoutExtension(fileName);
            var path = System.Web.Hosting.HostingEnvironment.MapPath(archiveRel);
            var fullPath = Path.Combine(path, $"{safeName}.{(exportType == "excel" ? "xlsx" : "pdf")}");

            if (exportType == "excel")
                await ExportExcel(reportType, fullPath);
            else
                await ExportPdf(reportType, fullPath);

            var fileOnly = Path.GetFileName(fullPath);
            var meta = await db.ReportDescriptions.FirstOrDefaultAsync(r => r.FileName == fileOnly);
            if (meta == null)
            {
                db.ReportDescriptions.Add(new ReportDescription
                {
                    FileName = fileOnly,
                    Description = description,
                    CreatedAt = DateTime.Now
                });
            }
            else
            {
                meta.Description = description;
            }
            await db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Saved report: {fileOnly}";
            return RedirectToAction("Index", new { reportType });
        }

        private async Task ExportExcel(string reportType, string fullPath)
        {
            using (var wb = new XLWorkbook())
            {
                if (reportType == "popular")
                {
                    var data = await PopularProducts();
                    var ws = wb.Worksheets.Add("Popular");
                    ws.Cell(1, 1).Value = "Product";
                    ws.Cell(1, 2).Value = "Orders";
                    ws.Cell(1, 3).Value = "Revenue";
                    int r = 2;
                    foreach (var x in data)
                    {
                        ws.Cell(r, 1).Value = x.ProductName;
                        ws.Cell(r, 2).Value = x.OrderCount;
                        ws.Cell(r, 3).Value = x.TotalRevenue;
                        r++;
                    }
                    ws.Columns().AdjustToContents();
                }
                else if (reportType == "sales")
                {
                    var data = await SalesFrequency();
                    var ws = wb.Worksheets.Add("Sales");
                    ws.Cell(1, 1).Value = "Date";
                    ws.Cell(1, 2).Value = "Orders";
                    ws.Cell(1, 3).Value = "Quantity";
                    ws.Cell(1, 4).Value = "Revenue";
                    int r = 2;
                    foreach (var x in data)
                    {
                        ws.Cell(r, 1).Value = x.OrderDate;
                        ws.Cell(r, 2).Value = x.TotalOrders;
                        ws.Cell(r, 3).Value = x.TotalQuantity;
                        ws.Cell(r, 4).Value = x.TotalRevenue;
                        r++;
                    }
                    ws.Columns().AdjustToContents();
                }
                else
                {
                    var data = await CustomerRanking();
                    var ws = wb.Worksheets.Add("Customers");
                    ws.Cell(1, 1).Value = "Customer";
                    ws.Cell(1, 2).Value = "Email";
                    ws.Cell(1, 3).Value = "Orders";
                    ws.Cell(1, 4).Value = "Qty";
                    ws.Cell(1, 5).Value = "Spent";
                    int r = 2;
                    foreach (var x in data)
                    {
                        ws.Cell(r, 1).Value = x.CustomerName;
                        ws.Cell(r, 2).Value = x.Email;
                        ws.Cell(r, 3).Value = x.TotalOrders;
                        ws.Cell(r, 4).Value = x.TotalQuantity;
                        ws.Cell(r, 5).Value = x.TotalSpent;
                        r++;
                    }
                    ws.Columns().AdjustToContents();
                }
                wb.SaveAs(fullPath);
            }
        }

        private async Task ExportPdf(string reportType, string fullPath)
        {
            using (var fs = new FileStream(fullPath, FileMode.Create, FileAccess.Write))
            using (var doc = new Document(PageSize.A4.Rotate(), 20, 20, 20, 20))
            {
                PdfWriter.GetInstance(doc, fs);
                doc.Open();
                var title = new Paragraph($"{reportType.ToUpper()} REPORT {DateTime.Now:yyyy-MM-dd}",
                    FontFactory.GetFont("Arial", 14, iTextSharp.text.Font.BOLD));
                doc.Add(title);
                doc.Add(new Paragraph(" "));

                PdfPTable table;
                if (reportType == "popular")
                {
                    var data = await PopularProducts();
                    table = new PdfPTable(3) { WidthPercentage = 100 };
                    table.AddCell("Product");
                    table.AddCell("Orders");
                    table.AddCell("Revenue");
                    foreach (var x in data)
                    {
                        table.AddCell(x.ProductName);
                        table.AddCell(x.OrderCount.ToString());
                        table.AddCell(x.TotalRevenue.ToString("0.00"));
                    }
                    doc.Add(table);
                }
                else if (reportType == "sales")
                {
                    var data = await SalesFrequency();
                    table = new PdfPTable(4) { WidthPercentage = 100 };
                    table.AddCell("Date");
                    table.AddCell("Orders");
                    table.AddCell("Quantity");
                    table.AddCell("Revenue");
                    foreach (var x in data)
                    {
                        table.AddCell(x.OrderDate.ToString("yyyy-MM-dd"));
                        table.AddCell(x.TotalOrders.ToString());
                        table.AddCell(x.TotalQuantity.ToString());
                        table.AddCell(x.TotalRevenue.ToString("0.00"));
                    }
                    doc.Add(table);
                }
                else
                {
                    var data = await CustomerRanking();
                    table = new PdfPTable(5) { WidthPercentage = 100 };
                    table.AddCell("Customer");
                    table.AddCell("Email");
                    table.AddCell("Orders");
                    table.AddCell("Qty");
                    table.AddCell("Spent");
                    foreach (var x in data)
                    {
                        table.AddCell(x.CustomerName);
                        table.AddCell(x.Email);
                        table.AddCell(x.TotalOrders.ToString());
                        table.AddCell(x.TotalQuantity.ToString());
                        table.AddCell(x.TotalSpent.ToString("0.00"));
                    }
                    doc.Add(table);
                }

                doc.Close();
            }
        }

        [HttpPost, ValidateAntiForgeryToken]
        public ActionResult Delete(string file)
        {
            if (string.IsNullOrWhiteSpace(file))
            {
                TempData["ErrorMessage"] = "Invalid file.";
                return RedirectToAction("Index");
            }

            var path = System.Web.Hosting.HostingEnvironment.MapPath(archiveRel);
            var full = Path.Combine(path, file);
            if (System.IO.File.Exists(full)) System.IO.File.Delete(full);

            var meta = db.ReportDescriptions.FirstOrDefault(r => r.FileName == file);
            if (meta != null)
            {
                db.ReportDescriptions.Remove(meta);
                db.SaveChanges();
            }

            TempData["SuccessMessage"] = "File deleted.";
            return RedirectToAction("Index");
        }

        // ✅ Edit Description (inline modal save)
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> EditDescription(string file, string description)
        {
            if (string.IsNullOrWhiteSpace(file))
            {
                TempData["ErrorMessage"] = "Invalid file name.";
                return RedirectToAction("Index");
            }

            var meta = await db.ReportDescriptions.FirstOrDefaultAsync(r => r.FileName == file);
            if (meta == null)
            {
                TempData["ErrorMessage"] = "Description not found.";
                return RedirectToAction("Index");
            }

            meta.Description = description;
            await db.SaveChangesAsync();

            TempData["SuccessMessage"] = $"Description updated for {file}.";
            return RedirectToAction("Index");
        }
    }
}

using Homework_03.Models;
using Homework_03.Models.ViewModels;
using PagedList;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace Homework_03.Controllers
{
    public class MaintainController : Controller
    {
        private readonly BikeStoreContext db = new BikeStoreContext();
        private const string VIRTUAL_IMAGE_ROOT = "~/Images/Bikes_Images/";

        // ========= INDEX =========
        public async Task<ActionResult> Index(int? customerPage, int? staffPage, int? productPage)
        {
            int pageSize = 5;

            ViewBag.Stores = await db.Stores.OrderBy(s => s.StoreName).ToListAsync();
            ViewBag.Managers = await db.StaffMembers.OrderBy(s => s.FirstName).ToListAsync();
            ViewBag.Brands = await db.Brands.OrderBy(b => b.BrandName).ToListAsync();
            ViewBag.Categories = await db.Categories.OrderBy(c => c.CategoryName).ToListAsync();

            // --- Get paginated sets ---
            var vm = new MaintainViewModel
            {
                Customers = db.Customers.OrderBy(c => c.FirstName)
                    .ToPagedList(customerPage ?? 1, pageSize),

                Staff = db.StaffMembers.Include(s => s.Store)
                    .OrderBy(s => s.FirstName)
                    .ToPagedList(staffPage ?? 1, pageSize),

                Products = db.Products
                    .Include(p => p.Brand).Include(p => p.Category)
                    .OrderBy(p => p.ProductName)
                    .ToPagedList(productPage ?? 1, pageSize)
            };

            // --- Image mapping for brands ---
            var imgMap = new Dictionary<int, string>();
            foreach (var p in vm.Products)
            {
                if (p.Brand != null)
                    imgMap[p.ProductId] = MapBrandImage(p.Brand.BrandName);
            }
            ViewBag.ProductImages = imgMap;

            return View(vm);
        }

        // ========= MAP IMAGES =========
        private string MapBrandImage(string brand)
        {
            var map = new Dictionary<string, string>
            {
                { "Electra", VIRTUAL_IMAGE_ROOT + "Electra_Cruiser 1.jpeg" },
                { "Haro", VIRTUAL_IMAGE_ROOT + "Haro_Bikes1.jpeg" },
                { "Heller", VIRTUAL_IMAGE_ROOT + "Heller_bike1.jpeg" },
                { "Pure Cycles", VIRTUAL_IMAGE_ROOT + "Pure_Cycles1.jpeg" },
                { "Ritchey", VIRTUAL_IMAGE_ROOT + "Ritchey_bike2.jpeg" },
                { "Strider", VIRTUAL_IMAGE_ROOT + "Strider_balance_bike1.jpeg" },
                { "Sun Bicycles", VIRTUAL_IMAGE_ROOT + "Sun_bicycles_retro.jpeg" },
                { "Surly", VIRTUAL_IMAGE_ROOT + "Surly_bike.jpeg" },
                { "Trek", VIRTUAL_IMAGE_ROOT + "Trek_Marlin_bike.jpeg" }
            };
            return map.ContainsKey(brand)
                ? map[brand]
                : VIRTUAL_IMAGE_ROOT + "Electra_Cruiser 1.jpeg";
        }

        // ========= STAFF =========
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> AddStaff(Staff model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required staff fields.";
                return RedirectToAction("Index");
            }

            db.StaffMembers.Add(model);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Staff added successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> EditStaff(Staff model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid staff edit.";
                return RedirectToAction("Index");
            }

            db.Entry(model).State = EntityState.Modified;
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Staff updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteStaff(int staffId)
        {
            var entity = await db.StaffMembers.FindAsync(staffId);
            if (entity == null)
            {
                TempData["ErrorMessage"] = "Staff not found.";
                return RedirectToAction("Index");
            }

            db.StaffMembers.Remove(entity);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Staff deleted successfully.";
            return RedirectToAction("Index");
        }

        // ========= CUSTOMERS =========
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> AddCustomer(Customer model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required customer fields.";
                return RedirectToAction("Index");
            }

            db.Customers.Add(model);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Customer added successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> EditCustomer(Customer model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid customer edit.";
                return RedirectToAction("Index");
            }

            db.Entry(model).State = EntityState.Modified;
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Customer updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteCustomer(int customerId)
        {
            var entity = await db.Customers.FindAsync(customerId);
            if (entity == null)
            {
                TempData["ErrorMessage"] = "Customer not found.";
                return RedirectToAction("Index");
            }

            db.Customers.Remove(entity);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Customer deleted successfully.";
            return RedirectToAction("Index");
        }

        // ========= PRODUCTS =========
        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> AddProduct(Product model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please fill in all required product fields.";
                return RedirectToAction("Index");
            }

            db.Products.Add(model);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Product added successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> EditProduct(Product model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Invalid product edit.";
                return RedirectToAction("Index");
            }

            db.Entry(model).State = EntityState.Modified;
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Product updated successfully.";
            return RedirectToAction("Index");
        }

        [HttpPost, ValidateAntiForgeryToken]
        public async Task<ActionResult> DeleteProduct(int productId)
        {
            var entity = await db.Products.FindAsync(productId);
            if (entity == null)
            {
                TempData["ErrorMessage"] = "Product not found.";
                return RedirectToAction("Index");
            }

            db.Products.Remove(entity);
            await db.SaveChangesAsync();
            TempData["SuccessMessage"] = "Product deleted successfully.";
            return RedirectToAction("Index");
        }
    }
}

using Homework_03.Models;
using Homework_03.Models.ViewModels;
using PagedList;
using PagedList.Mvc;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Mvc;

namespace BikeStores.Controllers
{
    public class HomeController : Controller
    {
            private readonly BikeStoreContext db = new BikeStoreContext();

            // images live here (you already have this path)
            private const string VIRTUAL_IMAGE_ROOT = "~/Images/Bikes_Images/";

            // GET: /
            public async Task<ActionResult> Index(
                int? customerPage, int? staffPage, int? productPage,
                int? brandId, int? categoryId)
            {
                const int pageSize = 5;

                // ---- dropdown sources (load sequentially to avoid "second operation" EF error)
                var brands = await db.Brands
                    .OrderBy(b => b.BrandName)
                    .ToListAsync();

                var categories = await db.Categories
                    .OrderBy(c => c.CategoryName)
                    .ToListAsync();

                var stores = await db.Stores
                    .OrderBy(s => s.StoreName)
                    .ToListAsync();

                var managers = await db.StaffMembers
                    .OrderBy(s => s.FirstName).ThenBy(s => s.LastName)
                    .ToListAsync();

                // ---- customers
                var customersQuery = db.Customers
                    .OrderBy(c => c.CustomerId).ThenBy(c => c.LastName);
                var customers = customersQuery.ToPagedList(customerPage ?? 1, pageSize);

            // ---- staff (include store + manager)
            var staffQuery = db.StaffMembers
                .Include(s => s.Store)
                .Include(s => s.Manager)
                .OrderBy(s => s.StaffId);
                var staff = staffQuery.ToPagedList(staffPage ?? 1, pageSize);

                // ---- products (with filters)
                var productsQuery = db.Products
                    .Include(p => p.Brand)
                    .Include(p => p.Category)
                    .OrderBy(p => p.ProductName)
                    .AsQueryable();

                if (brandId.HasValue) productsQuery = productsQuery.Where(p => p.BrandId == brandId.Value);
                if (categoryId.HasValue) productsQuery = productsQuery.Where(p => p.CategoryId == categoryId.Value);

                var products = productsQuery.ToPagedList(productPage ?? 1, pageSize);

                // map productId -> image url based on brand
                var productImages = products
                    .ToDictionary(p => p.ProductId, p => MapBrandImage(p.Brand?.BrandName ?? string.Empty));

                // pass dropdowns + image map
                ViewBag.Stores = stores;
                ViewBag.Managers = managers;
                ViewBag.ProductImages = productImages;

                var vm = new HomeViewModel
                {
                    Customers = customers,
                    Staff = staff,
                    Products = products,
                    Brands = brands,
                    Categories = categories,
                    BrandId = brandId,
                    CategoryId = categoryId
                };

                return View(vm);
            }

            // -------------------- Add Staff (modal on Home)
            [HttpPost, ValidateAntiForgeryToken]
            public async Task<ActionResult> AddStaff(Staff model)
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Please complete all required Staff fields.";
                    return RedirectToAction("Index");
                }

                // ensure ManagerId null if not chosen
                if (model.ManagerId.HasValue && model.ManagerId.Value == 0)
                    model.ManagerId = null;

                db.StaffMembers.Add(model);
                await db.SaveChangesAsync();

                TempData["SuccessMessage"] = "Staff member added.";
                return RedirectToAction("Index");
            }

            // -------------------- Add Customer (modal on Home)
            [HttpPost, ValidateAntiForgeryToken]
            public async Task<ActionResult> AddCustomer(Customer model)
            {
                if (!ModelState.IsValid)
                {
                    TempData["ErrorMessage"] = "Please complete all required Customer fields.";
                    return RedirectToAction("Index");
                }

                db.Customers.Add(model);
                await db.SaveChangesAsync();

                TempData["SuccessMessage"] = "Customer added.";
                return RedirectToAction("Index");
            }

            // -------------------- Helpers
            private string MapBrandImage(string brand)
            {
                var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                { "Electra",      VIRTUAL_IMAGE_ROOT + "Electra_Cruiser 1.jpeg" },
                { "Haro",         VIRTUAL_IMAGE_ROOT + "Haro_Bikes1.jpeg" },
                { "Heller",       VIRTUAL_IMAGE_ROOT + "Heller_bike1.jpeg" },
                { "Pure Cycles",  VIRTUAL_IMAGE_ROOT + "Pure_Cycles1.jpeg" },
                { "Ritchey",      VIRTUAL_IMAGE_ROOT + "Ritchey_bike2.jpeg" },
                { "Strider",      VIRTUAL_IMAGE_ROOT + "Strider_balance_bike1.jpeg" },
                { "Sun Bicycles", VIRTUAL_IMAGE_ROOT + "Sun_bicycles_retro.jpeg" },
                { "Surly",        VIRTUAL_IMAGE_ROOT + "Surly_bike.jpeg" },
                { "Trek",         VIRTUAL_IMAGE_ROOT + "Trek_Marlin_bike.jpeg" }
            };

                return map.ContainsKey(brand) ? map[brand] : VIRTUAL_IMAGE_ROOT + "Electra_Cruiser 1.jpeg";
            }
    }
    
}

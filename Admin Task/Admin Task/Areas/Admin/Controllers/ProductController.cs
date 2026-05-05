using Admin_Task.DAL;
using Admin_Task.Migrations;
using Admin_Task.Models;
using Microsoft.AspNetCore.Mvc;

namespace Admin_Task.Areas.Admin.Controllers
{
        [Area("Admin")]
        public class ProductController : Controller
        {
            private readonly AppDbContext _context;
            public ProductController(AppDbContext context)
            {
                _context = context;
            }
            public IActionResult Index()
            {
                List<Product> products = _context.Products
                    .ToList();
                return View(products);
            }
            public IActionResult Create()
            {
                return View();
            }
            [HttpPost]
            public IActionResult Create(Product product)
            {
                if (!ModelState.IsValid) return View(product);

                _context.Products.Add(product);
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }

            [HttpPost]
            public IActionResult Delete(int? id)
            {
                Product product = _context.Products.Find(id);
                product.IsDeleted = true;
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            [HttpPost]
            public IActionResult Restore(int? id)
            {
                Product product = _context.Products.Find(id);
                product.IsDeleted = false;
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            public IActionResult Update(int id)
            {
                Product product = _context.Products.Find(id);
                return View(product);
            }
            [HttpPost]
            public IActionResult Update(Product product)
            {
                if (!ModelState.IsValid) return View(product);


                Product OldProducts = _context.Products.Find(product.Id);
                OldProducts.Title = product.Title;
                OldProducts.ImageUrl = product.ImageUrl;
                OldProducts.Category = product.Category;
                _context.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
        }
}

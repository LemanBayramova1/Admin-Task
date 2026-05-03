using Admin_Task.DAL;
using Admin_Task.Migrations;
using Admin_Task.Models;
using Microsoft.AspNetCore.Mvc;

namespace Admin_Task.Areas.Admin.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;
        public ProductController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var products = _context.Products.Where(p => !p.IsDeleted).ToList();
            return View(products);
        }
        public IActionResult Create()
        {
            return View();
        }

        public IActionResult Create(Product product)
        {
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
    }
}

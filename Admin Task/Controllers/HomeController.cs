using Admin_Task.DAL;
using Microsoft.AspNetCore.Mvc;

namespace Admin_Task.Controllers
{
    public class HomeController : Controller
    {
      private readonly AppDbContext _context;
        public HomeController(AppDbContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            var products = _context.Products.Where(p => !p.IsDeleted).ToList();
            return View(products);
        }
    }
}

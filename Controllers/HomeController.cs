using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication13.DAL;
using WebApplication13.Models;

namespace WebApplication13.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _db;
        public HomeController(AppDbContext db)
        {
            _db = db;
        }
        public IActionResult Index()
        {
            List<Product> products = _db.Products
                .Include(p => p.Reviews)
                //.Include(p => p.Tags)
                //.Include(p => p.Categories)
                .ToList();
            return View(products);
        }
        public IActionResult Details(int id)
        {

            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace WebApplication13.Areas.Admin.Controllers
{
        [Area("Admin")]
    
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

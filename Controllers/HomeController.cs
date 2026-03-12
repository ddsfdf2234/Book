using Microsoft.AspNetCore.Mvc;
using Book.Models;

namespace Book.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            
            if (!HttpContext.Session.GetInt32("UserId").HasValue)
            {
                return RedirectToAction("Login", "Account");
            }

            return View();
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}
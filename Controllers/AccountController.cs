using Microsoft.AspNetCore.Mvc;
using Book.Models;
using Book.Data;

namespace Book.Controllers
{
    public class AccountController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AccountController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: /Account/Login
        public IActionResult Login()
        {
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        public IActionResult Login(string login, string password)
        {
            var user = _context.Users.FirstOrDefault(u => u.Login == login && u.Password == password);

            if (user != null)
            {
                HttpContext.Session.SetInt32("UserId", user.IdUser);
                HttpContext.Session.SetString("UserLogin", user.Login);
                HttpContext.Session.SetInt32("UserRole", user.IdRole);

             
                if (user.IdRole == 1) // Admin
                {
                    return RedirectToAction("Index", "Adminn");
                }
                else // User
                {
                    return RedirectToAction("Index", "Recipes");
                }
            }

            ViewBag.Error = "Неверный логин или пароль";
            return View();
        }

      
        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        public IActionResult AccessDenied()
        {
            return View();
        }
    }
}
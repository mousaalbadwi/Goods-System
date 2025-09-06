using GoodsDistributionSystem.Domain.Entities;
using GoodsDistributionSystem.Persistence.Contexts;
using GoodsDistributionSystem.Web.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Linq;

namespace GoodsDistributionSystem.Web.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;

        public AccountController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(LoginViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var user = _context.Users.SingleOrDefault(u => u.Username == model.PhoneNumber);

            if (user == null || !BCrypt.Net.BCrypt.Verify(model.Password, user.PasswordHash))
            {
                ModelState.AddModelError(string.Empty, "Invalid phone number or password.");
                return View(model);
            }

            HttpContext.Session.SetString("UserPhone", user.Username);
            HttpContext.Session.SetString("UserName", user.FullName ?? "");

            return RedirectToAction("Index", "Welcome");
        }

        [HttpGet]
        public IActionResult SignUp()
        {
            return View();
        }

        [HttpPost]
        public IActionResult SignUp(UserViewModel model)
        {
            if (!ModelState.IsValid)
                return View(model);

            var userExists = _context.Users.Any(u => u.Username == model.PhoneNumber);
            if (userExists)
            {
                ModelState.AddModelError("PhoneNumber", "This phone number is already registered.");
                return View(model);
            }

            var user = new User
            {
                Username = model.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(model.Password),
                FullName = model.FullName
            };

            _context.Users.Add(user);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}

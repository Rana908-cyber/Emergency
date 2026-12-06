using Emergency_R_S.Data;
using Emergency_R_S.Models;
using Microsoft.AspNetCore.Mvc;

namespace Emergency_R_S.Controllers
{
    public class AuthController : Controller
    {
        private readonly EmgDBcontext _context;

        public AuthController(EmgDBcontext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(string name, string email, string password, string role)
        {
            var existingUser = _context.Users.FirstOrDefault(u => u.Email == email);
            if (existingUser != null)
            {
                ViewBag.Error = "This email is already registered!";
                return View();
            }

            var newUser = new User
            {
                Name = name,
                Email = email,
                Password = password,
                Role = role
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            return RedirectToAction("Login");
        }

        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Login(string email, string password, string role)
        {
            var user = _context.Users.FirstOrDefault(u =>
                u.Email == email &&
                u.Password == password &&
                u.Role == role);

            if (user == null)
            {
                ViewBag.Error = "Invalid email, password, or role!";
                return View();
            }

            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserRole", user.Role);

            if (user.Role == "admin")
            {
                return RedirectToAction("Index", "Admin");
            }
            else if (user.Role == "team")
            {
                return RedirectToAction("Index", "Team");
            }
            else
            {
                return RedirectToAction("Index", "Citizen");
            }
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
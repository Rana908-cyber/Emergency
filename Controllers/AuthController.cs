using Emergency_R_S.Data;
using Emergency_R_S.Models;
using Microsoft.AspNetCore.Identity;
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
        [ValidateAntiForgeryToken]
        public IActionResult Register(string name, string email, string password)
        {
            name = name?.Trim() ?? string.Empty;
            email = email?.Trim() ?? string.Empty;

            var existingUser = _context.Users.FirstOrDefault(u => u.Email == email);
            if (existingUser != null)
            {
                ViewBag.Error = "This email is already registered!";
                return View();
            }

            var hash = new PasswordHasher<User>();
            var newUser = new User
            {
                Name = name,
                Email = email,
                Role = "Citizen"
            };

            newUser.Password = hash.HashPassword(newUser, password);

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
        [ValidateAntiForgeryToken]
        public IActionResult Login(string email, string password)
        {
            email = email?.Trim() ?? string.Empty;

            var user = _context.Users.FirstOrDefault(u => u.Email == email);
            var hasher = new PasswordHasher<User>();

            if (user == null ||
                string.IsNullOrEmpty(password) ||
                hasher.VerifyHashedPassword(user, user.Password, password) == PasswordVerificationResult.Failed)
            {
                ViewBag.Error = "Invalid email, password, or role!";
                return View();
            }
          
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("Role", user.Role);

            if (user.Role == "Admin" || user.Role == "Manager")
            {
                return RedirectToAction("Index", "Admin");
            }
           
            else if (user.Role == "Team")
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
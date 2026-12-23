using Emergency_R_S.Data;
using Emergency_R_S.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Emergency_R_S.Controllers
{
    public class ManagerController : Controller
    {
        private readonly EmgDBcontext context;
        public ManagerController(EmgDBcontext context)
        {
            this.context = context;
        }

        private bool IsManager()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("Role");
            return userId != null && role == "Manager";
        }
        [HttpGet]
        public IActionResult Index()
        {
            if (!IsManager())
                return RedirectToAction("Login", "Auth");

            var userId = HttpContext.Session.GetInt32("UserId")!.Value;
            var currentUser = context.Users.Find(userId);

            ViewBag.UserName = currentUser?.Name ?? "Manager";
            ViewBag.UserEmail = currentUser?.Email ?? "—";
            ViewBag.UserRole = currentUser?.Role ?? "Manager";

            ViewBag.Admins = context.Users.Where(u => u.Role == "Admin").OrderBy(u => u.Name).ToList();

            ViewBag.Citizens = context.Users.Where(u => u.Role == "Citizen").OrderBy(u => u.Name).ToList();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddAdmin(int userId)
        {
            if (!IsManager())
                return RedirectToAction("Login", "Auth");

            var user = context.Users.FirstOrDefault(u => u.Id == userId && u.Role == "Citizen");
            if (user == null)
            {
                TempData["Error"] = "User not found or already an Admin.";
                return RedirectToAction("Index");
            }
            user.Role = "Admin";
            context.SaveChanges();
            TempData["Success"] = "Admin added successfully!";
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult RemoveAdmin(int id)
        {
            if (!IsManager())
                return RedirectToAction("Login", "Auth");

            var admin = context.Users.FirstOrDefault(u => u.Id == id && u.Role == "Admin");
            if (admin != null)
            {
                admin.Role = "Citizen"; 
                context.SaveChanges();
                TempData["Success"] = $"Admin access removed from {admin.Name}.";
            }

            return RedirectToAction("Index");
        }


    }
}

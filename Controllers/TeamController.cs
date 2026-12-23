using Emergency_R_S.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Emergency_R_S.Controllers
{
    public class TeamController : Controller
    {
        private readonly EmgDBcontext context;

        public TeamController(EmgDBcontext context)
        {
            this.context = context;
        }

        public IActionResult Index()
        {
            var teamId = HttpContext.Session.GetInt32("TeamId");
            var role = HttpContext.Session.GetString("Role");
            if (teamId == null || role != "Team") return RedirectToAction("Login", "Auth");

            var userId = HttpContext.Session.GetInt32("UserId");
            ViewBag.CurrentUser = userId != null ? context.Users.Find(userId.Value) : null;
            ViewBag.Team = context.Teams.Find(teamId.Value);

            var emgs = context.Emergencies
                .Include(e => e.User)
                .Where(e => e.TeamId == teamId.Value)
                .OrderByDescending(e => e.Id)
                .ToList();

            return View(emgs);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Start(int id)
        {
            var teamId = HttpContext.Session.GetInt32("TeamId");
            var role = HttpContext.Session.GetString("Role");
            if (teamId == null || role != "Team") return RedirectToAction("Login", "Auth");

            var emg = context.Emergencies.FirstOrDefault(e => e.Id == id && e.TeamId == teamId.Value);

            if (emg != null && emg.Status == "In Progress")
            {
                emg.Status = "Working";
                context.SaveChanges();
            }

            return RedirectToAction("Index");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Done(int id)
        {
            var teamId = HttpContext.Session.GetInt32("TeamId");
            var role = HttpContext.Session.GetString("Role");
            if (teamId == null || role != "Team") return RedirectToAction("Login", "Auth");

            var emg = context.Emergencies.FirstOrDefault(e => e.Id == id && e.TeamId == teamId.Value);
            var team = context.Teams.Find(teamId.Value);

            if (emg != null && emg.Status != "Resolved")
            {
                emg.Status = "Resolved";

                var hasOther = context.Emergencies.Any(e =>
                    e.TeamId == teamId.Value &&
                    e.Id != id &&
                    e.Status != "Resolved");

                if (team != null && !hasOther)
                {
                    team.IsAvailable = true;
                }

                context.SaveChanges();
            }

            return RedirectToAction("Index");
        }
    }
}
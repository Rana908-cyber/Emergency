using Emergency_R_S.Data;
using Emergency_R_S.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
namespace Emergency_R_S.Controllers
{
    public class AdminController : Controller
    {
        private readonly EmgDBcontext context;
        public AdminController(EmgDBcontext context)
        {
            this.context = context;
        }

        private bool IsAdmin()
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            var role = HttpContext.Session.GetString("Role");
            return userId != null && (role == "Admin" || role == "Manager");
            //return true;
        }
        public IActionResult Index(string s)
        {
            if (!IsAdmin()) return RedirectToAction("login", "Auth");

            var emergencies = context.Emergencies.Include(e => e.User).Include(e => e.Team).AsQueryable();

            if (!string.IsNullOrWhiteSpace(s))
            {
                s = s.Trim();
                emergencies = emergencies.Where(e =>
                    e.Description.Contains(s) ||
                    e.Location.Contains(s) ||
                    e.Type.Contains(s) ||
                    e.Level.Contains(s) ||
                    e.Status.Contains(s) ||
                    (e.Team != null && e.Team.Name.Contains(s)));
            }

            var emgL = emergencies.ToList();
            var teamsL = context.Teams.ToList();

            ViewBag.CurrentSearch = s;
            ViewBag.Teams = teamsL;
            ViewBag.AvailableTeams = teamsL.Where(t => t.IsAvailable).ToList();

            ViewBag.TotalEmergencies = emgL.Count;
            ViewBag.ResolvedCount = emgL.Count(e => e.Status == "Resolved");
            ViewBag.TeamsCount = teamsL.Count;
            var userId = HttpContext.Session.GetInt32("UserId");
            var currentUser = userId != null
                ? context.Users.Find(userId.Value)
                : context.Users.FirstOrDefault(u => u.Role == "Admin") ?? context.Users.FirstOrDefault();
            ViewBag.CurrentUser = currentUser;
            ViewBag.UserName = currentUser?.Name ?? "Admin";
            ViewBag.UserEmail = currentUser?.Email ?? "—";
            ViewBag.UserRole = currentUser?.Role ?? "Admin";
            ViewBag.Users = context.Users.Where(u => u.Role == "Citizen").ToList();

            return View(emgL);
        }

        [HttpGet]
        public IActionResult AssignTeam(int id)
        {
            if (!IsAdmin()) return RedirectToAction("login", "Auth");

            var emg = context.Emergencies.Include(e => e.User).Include(e => e.Team).FirstOrDefault(e => e.Id == id);

            if (emg == null) return NotFound();

            ViewBag.Teams = context.Teams.Where(t => t.IsAvailable).ToList();
            return View(emg);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AssignTeam(int emergencyId, int teamId)
        {
            if (!IsAdmin()) return RedirectToAction("login", "Auth");

            var emg = context.Emergencies.Find(emergencyId);
            var team = context.Teams.Find(teamId);
            if (emg != null && emg.Status != "Resolved" && team != null && team.IsAvailable)
            {
                emg.TeamId = teamId;
                emg.Status = "In Progress";
                team.IsAvailable = false;
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResolveEmergency(int id)
        {
            if (!IsAdmin()) return RedirectToAction("login", "Auth");

            var emg = context.Emergencies.Find(id);
            if (emg != null)
            {
                emg.Status = "Resolved";
                if (emg.TeamId.HasValue)
                {
                    var team = context.Teams.Find(emg.TeamId.Value);
                    if (team != null) team.IsAvailable = true;
                }
                context.SaveChanges();
            }
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult AddTeam()
        {
            
            if (!IsAdmin()) return RedirectToAction("login", "Auth");

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddTeam(Team team , int leaderId)
        {
            if (!IsAdmin()) return RedirectToAction("login", "Auth");
            var userId = HttpContext.Session.GetInt32("UserId");
            var leader = context.Users.FirstOrDefault(u => u.Id == leaderId);
            if (leader != null)
            {
                leader.Role = "Team";
            }
            team.IsAvailable = true;
            context.Teams.Add(team);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (!IsAdmin()) return RedirectToAction("login", "Auth");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Emergency emergency)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            ViewBag.CurrentUser = userId != null
                ? context.Users.Find(userId.Value)
                : context.Users.FirstOrDefault(u => u.Role == "Admin") ?? context.Users.FirstOrDefault();
            if (!IsAdmin() || userId == null)
            {
                return RedirectToAction("login", "Auth");
            }
            emergency.UserId = userId.Value;
            emergency.Createdat = DateTime.Now;
            context.Emergencies.Add(emergency);
            context.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (!IsAdmin()) return RedirectToAction("login", "Auth");

            var emg = context.Emergencies.FirstOrDefault(x => x.Id == id);
            if (emg == null) return NotFound();
            return View(emg);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Emergency emergency)
        {
            if (!IsAdmin()) return RedirectToAction("login", "Auth");
            var userId = HttpContext.Session.GetInt32("UserId");
            ViewBag.CurrentUser = userId != null
                ? context.Users.Find(userId.Value)
                : context.Users.FirstOrDefault(u => u.Role == "Admin") ?? context.Users.FirstOrDefault();

            var emg = context.Emergencies.FirstOrDefault(x => x.Id == emergency.Id);
            if (emg == null) return NotFound();

            emg.Description = emergency.Description;
            emg.Location = emergency.Location;
            emg.Type = emergency.Type;
            emg.Level = emergency.Level;

            context.SaveChanges();
            return RedirectToAction("Index");

        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!IsAdmin()) return RedirectToAction("login", "Auth");

            var emg = context.Emergencies.FirstOrDefault(e => e.Id == id);
            if (emg == null) return NotFound();

            if (emg.TeamId.HasValue)
            {
                var team = context.Teams.Find(emg.TeamId.Value);
                if (team != null) team.IsAvailable = true;
            }

            context.Emergencies.Remove(emg);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            if (!IsAdmin()) return RedirectToAction("login", "Auth");
            var emg = context.Emergencies.Include(x => x.User).Include(x => x.Team).FirstOrDefault(e => e.Id == id);
            if (emg == null) return NotFound();

            return View(emg);
        }



    }
}

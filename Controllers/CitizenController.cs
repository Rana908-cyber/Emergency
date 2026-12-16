using Emergency_R_S.Data;
using Emergency_R_S.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Emergency_R_S.Services;

namespace Emergency_R_S.Controllers
{
    public class CitizenController : Controller
    {
        private readonly EmgDBcontext context;
        private readonly GeminiAiService geminiAiService;

        public CitizenController(EmgDBcontext context, GeminiAiService geminiAiService)
        {
            this.context = context;
            this.geminiAiService = geminiAiService;
        }
        public IActionResult Index()
        {

            var userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)            {
                return RedirectToAction("login", "Auth");
            }
            var currentUser = context.Users.FirstOrDefault(u => u.Id == userid.Value);
            ViewBag.CurrentUser = currentUser;
            var emg = context.Emergencies
                .Where(x => x.UserId == userid.Value)
                .OrderByDescending(x => x.Createdat)
                .ToList();
            return View(emg);
        }
        [HttpGet]   
        public IActionResult Create()
        {
            var userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("login", "Auth");
            }
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Emergency emergency)
        {
            var userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("login", "Auth");
            }
            emergency.UserId = userid.Value;
            emergency.Createdat = DateTime.Now;
            if (string.IsNullOrWhiteSpace(emergency.Status))
            {
                emergency.Status = "Pending";
            }
            emergency.AiAdvice = await geminiAiService.GetFirstAidAdviceAsync(
            emergency.Description ?? "",
            emergency.Type ?? "Medical",
            emergency.Level ?? "Medium"
    );
            context.Emergencies.Add(emergency);
            context.SaveChanges();
            return RedirectToAction("Index");
        }
        [HttpPost]
        public async Task<IActionResult> TranslateAdvice([FromBody] string adviceText)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return Unauthorized();

            var translated = await geminiAiService.TranslateToArabicAsync(adviceText);
            if (string.IsNullOrWhiteSpace(translated))
                return BadRequest("Translation failed");

            return Json(new { translated });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("login", "Auth");
            }
            var emg = context.Emergencies.FirstOrDefault(x => x.Id == id && x.UserId == userid.Value);
            if (emg == null) return NotFound();
            if (emg.Status != "Pending")
            {
                ModelState.AddModelError(string.Empty, "Cann't Edit Emergency");
                return RedirectToAction("Index");
            }
            return View(emg);

        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Emergency emergency)
        {
            var userid = HttpContext.Session.GetInt32("UserId");
            if (userid == null)
            {
                return RedirectToAction("login", "Auth");
            }
            var emg = context.Emergencies.FirstOrDefault(x => x.Id == emergency.Id && x.UserId == userid.Value);
            if (emg == null) return NotFound();
            if (emg.Status != "Pending")
            {
                ModelState.AddModelError(string.Empty, "Cann't Edit Emergency");
                return RedirectToAction("Index");
            }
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
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("login", "Auth");

            var emg = context.Emergencies.FirstOrDefault(e => e.Id == id && e.UserId == userId.Value);
            if (emg == null) return NotFound();
            if (emg.Status != "Pending")
            {
                ModelState.AddModelError(string.Empty, "Cann't Delete Emergency");
                return RedirectToAction("Index");
            }
            context.Emergencies.Remove(emg);
            context.SaveChanges();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Details(int id)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null) return RedirectToAction("login", "Auth");
            var emg = context.Emergencies.Include(x => x.Team).FirstOrDefault(e => e.Id == id && e.UserId == userId.Value);
            if (emg == null) return NotFound();

            return View(emg);
        }

    }
}

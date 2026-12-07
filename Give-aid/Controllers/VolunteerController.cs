using Give_aid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Give_aid.Controllers
{
    public class VolunteerController : Controller
    {
        private readonly ApplicationDbContext _context;

        public VolunteerController(ApplicationDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public IActionResult Create(int? eventId)
        {
            ViewBag.Events = new SelectList(_context.Events, "Id", "Title", eventId);
            return View();
        }

        [HttpPost]
        public IActionResult Create(Volunteer volunteer)
        {
            if (!ModelState.IsValid)
            {
                ViewBag.Events = new SelectList(_context.Events, "Id", "Title");
                return View(volunteer);
            }

            _context.Volunteers.Add(volunteer);
            _context.SaveChanges();
            TempData["SuccessMessage"] = "Thank you for registering as a volunteer!";
            return RedirectToAction("Index", "EventNgoes");
        }

        [HttpGet]
        public async Task<IActionResult> Index(int? eventId)
        {
            if (eventId != null)
            {
                var eventVolunteers = await _context.Volunteers
                    .Include(v => v.Event)
                    .Where(v => v.Event_Id == eventId)
                    .ToListAsync();
                return View(eventVolunteers);
            }
            else
            {
                var allVolunteers = await _context.Volunteers
                    .Include(v => v.Event)
                    .ToListAsync();
                return View(allVolunteers);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Accept(int id)
        {
            var volunteer = await _context.Volunteers.FindAsync(id);
            if (volunteer != null)
            {
                volunteer.Status = "Accepted";
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Volunteer");
            }

            TempData["Error"] = "Something went wrong.";
            return RedirectToAction("Index", "Volunteer");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var volunteer = await _context.Volunteers.FindAsync(id);
            if (volunteer != null)
            {
                _context.Volunteers.Remove(volunteer);
                await _context.SaveChangesAsync();
                return RedirectToAction("Index", "Volunteer");
            }

            TempData["Error"] = "Something went wrong.";
            return RedirectToAction("Index", "Volunteer");
        }
    }
}

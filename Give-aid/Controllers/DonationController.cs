using Give_aid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Give_aid.Controllers
{
    public class DonationController : Controller
    {
        private readonly ApplicationDbContext _context;

        public DonationController(ApplicationDbContext context)
        {
            _context = context;
        }

        // USER SIDE: GET /Donation/Create?causeId=1 (or /Donation/Create from navbar)
        [HttpGet]
        public IActionResult Create(int? causeId)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Please log in first to make a donation.";
                return RedirectToAction("Login", "User");
            }

            ViewBag.Causes = new SelectList(_context.Causes.ToList(), "Id", "Cause_Name", causeId);
            var model = new Donation
            {
                Cause_Id = causeId ?? 0
            };
            return View(model);
        }

        // USER SIDE: POST /Donation/Create
        [HttpPost]
        public IActionResult Create(Donation donation)
        {
            var userId = HttpContext.Session.GetInt32("UserId");
            if (userId == null)
            {
                TempData["Error"] = "Please log in first to make a donation.";
                return RedirectToAction("Login", "User");
            }

            donation.User_Id = userId.Value;
            donation.CreatedAt = DateTime.UtcNow;

            ModelState.Remove("User");
            ModelState.Remove("Cause");

            if (!ModelState.IsValid)
            {
                ViewBag.Causes = new SelectList(_context.Causes.ToList(), "Id", "Cause_Name", donation.Cause_Id);
                return View(donation);
            }

            _context.Donations.Add(donation);
            _context.SaveChanges();

            TempData["Success"] = "Thank you! Your donation has been recorded.";
            return RedirectToAction("Index", "Cause");
        }

        // ADMIN SIDE: GET /Donation/Admin?causeId=1 (or /Donation/Admin for all)
        [HttpGet]
        public IActionResult Admin(int? causeId)
        {
            ViewBag.Causes = new SelectList(_context.Causes.ToList(), "Id", "Cause_Name", causeId);
            ViewBag.SelectedCauseId = causeId;

            var query = _context.Donations
                .Include(d => d.User)
                .Include(d => d.Cause)
                .AsQueryable();

            if (causeId.HasValue && causeId.Value > 0)
            {
                query = query.Where(d => d.Cause_Id == causeId.Value);
                var cause = _context.Causes.Find(causeId.Value);
                ViewBag.CauseName = cause?.Cause_Name;
            }

            var donations = query.OrderByDescending(d => d.CreatedAt).ToList();
            return View(donations);
        }

        // ADMIN SIDE: POST /Donation/Delete
        [HttpPost]
        public IActionResult Delete(int id, int? causeId)
        {
            var donation = _context.Donations.Find(id);
            if (donation == null)
            {
                TempData["Error"] = "Donation record not found.";
            }
            else
            {
                _context.Donations.Remove(donation);
                _context.SaveChanges();
                TempData["Success"] = "Donation deleted successfully.";
            }

            return RedirectToAction("Admin", new { causeId });
        }
    }
}

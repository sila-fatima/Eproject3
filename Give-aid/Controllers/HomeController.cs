using Give_aid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Give_aid.Controllers
{
    public class HomeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var events = _context.Events.OrderByDescending(e => e.Date).ToList();

            ViewBag.Events = new SelectList(events, "Id", "Title");
            ViewBag.LatestEvents = events.Take(3).ToList();

            ViewBag.Causes = _context.Causes
                .Include(c => c.Donation)
                .ToList();

            ViewBag.LatestDonations = _context.Donations
                .Include(d => d.User)
                .Include(d => d.Cause)
                .OrderByDescending(d => d.CreatedAt)
                .Take(3)
                .ToList();

            ViewBag.GalleryPhotos = _context.Galleries
                .Include(g => g.Event)
                .Take(8)
                .ToList();

            ViewBag.TotalRaised = _context.Donations.Sum(d => (long?)d.Amount) ?? 0;

            return View(new Volunteer());
        }
    }
}

using Give_aid.Models;
using Microsoft.AspNetCore.Mvc;

namespace Give_aid.Controllers
{
    public class AboutUsController : Controller
    {
        private readonly ApplicationDbContext _context;

        public AboutUsController(ApplicationDbContext context)
        {
            _context = context;
        }

        // USER SIDE: GET /AboutUs/Index
        [HttpGet]
        public IActionResult Index()
        {
            var sections = _context.WebsiteInfo.ToList();
            ViewBag.Partners = _context.Partners.Where(p => p.Status == "Accepted").ToList();
            ViewBag.Ngos = _context.NGOs.Where(p => p.Status == "Accepted").ToList();
            return View(sections);
        }


        // ADMIN SIDE: GET /AboutUs/Admin
        [HttpGet]
        public IActionResult Admin()
        {
            var sections = _context.WebsiteInfo.ToList();
            return View(sections);
        }

        // ADMIN SIDE: GET /AboutUs/Create
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        // ADMIN SIDE: POST /AboutUs/Create
        [HttpPost]
        public IActionResult Create(AboutUs aboutUs)
        {
            if (!ModelState.IsValid)
            {
                return View(aboutUs);
            }

            _context.WebsiteInfo.Add(aboutUs);
            _context.SaveChanges();

            TempData["Successabus"] = "Section added successfully!";
            return RedirectToAction("Admin");
        }

        // ADMIN SIDE: GET /AboutUs/Edit/5
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var section = _context.WebsiteInfo.Find(id);
            if (section == null)
            {
                TempData["Error"] = "Section not found.";
                return RedirectToAction("Admin");
            }
            return View(section);
        }

        // ADMIN SIDE: POST /AboutUs/Edit
        [HttpPost]
        public IActionResult Edit(AboutUs aboutUs)
        {
            if (!ModelState.IsValid)
            {
                return View(aboutUs);
            }

            var existing = _context.WebsiteInfo.Find(aboutUs.Id);
            if (existing == null)
            {
                TempData["Error"] = "Section not found.";
                return RedirectToAction("Admin");
            }

            existing.Category = aboutUs.Category;
            existing.Detail = aboutUs.Detail;
            _context.SaveChanges();

            TempData["SuccessAbus"] = "Section updated successfully!";
            return RedirectToAction("Admin");
        }

        // ADMIN SIDE: POST /AboutUs/Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var section = _context.WebsiteInfo.Find(id);
            if (section == null)
            {
                TempData["Error"] = "Section not found.";
                return RedirectToAction("Admin");
            }

            _context.WebsiteInfo.Remove(section);
            _context.SaveChanges();

            TempData["Successabus"] = "Section deleted successfully!";
            return RedirectToAction("Admin");
        }
    }
}

using Give_aid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_aid.Controllers
{
    public class CauseController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public CauseController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet]
        public IActionResult Admin()
        {
            var causes = _context.Causes.Include(c => c.Donation).ToList();
            return View(causes);
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Cause cause, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }

                cause.Image = "/images/" + uniqueFileName;
            }

            ModelState.Remove("Image");
            ModelState.Remove("Donation");

            if (!ModelState.IsValid || string.IsNullOrEmpty(cause.Image))
            {
                if (string.IsNullOrEmpty(cause.Image))
                {
                    ModelState.AddModelError("Image", "Please select an image.");
                }
                return View(cause);
            }

            _context.Causes.Add(cause);
            _context.SaveChanges();
            TempData["Success"] = "Cause added successfully!";
            return RedirectToAction("Admin");
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var cause = _context.Causes.Find(id);
            if (cause == null)
            {
                TempData["Error"] = "Cause not found.";
                return RedirectToAction("Admin");
            }
            return View(cause);
        }

        [HttpPost]
        public IActionResult Edit(Cause cause, IFormFile? ImageFile)
        {
            var existingCause = _context.Causes.Find(cause.Id);
            if (existingCause == null)
            {
                TempData["Error"] = "Cause not found.";
                return RedirectToAction("Admin");
            }

            if (string.IsNullOrWhiteSpace(cause.Cause_Name))
            {
                ModelState.AddModelError("Cause_Name", "Please enter the cause.");
                cause.Image = existingCause.Image;
                return View(cause);
            }

            existingCause.Cause_Name = cause.Cause_Name;

            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + ImageFile.FileName;
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }

                existingCause.Image = "/images/" + uniqueFileName;
            }

            _context.SaveChanges();
            TempData["Success"] = "Cause updated successfully!";
            return RedirectToAction("Admin");
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            var cause = _context.Causes.Find(id);
            if (cause == null)
            {
                TempData["Error"] = "Cause not found.";
                return RedirectToAction("Admin");
            }

            _context.Causes.Remove(cause);
            _context.SaveChanges();
            TempData["Success"] = "Cause deleted successfully!";
            return RedirectToAction("Admin");
        }


        public IActionResult Index()
        {
            var causes = _context.Causes.Include(c => c.Donation).ToList();
            return View(causes);
        }
    }
}

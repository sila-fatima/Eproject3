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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(EventNgo eventngo, IFormFile? image)
        {
            var existingevent = await _context.Events.AsNoTracking().FirstOrDefaultAsync(e => e.Id == eventngo.Id);
            if (existingevent == null)
            {
                TempData["Error"] = "Event not found.";
                return RedirectToAction("Admin", "EventNgoes");
            }

            ModelState.Remove("Image");
            

            if (image != null && image.Length > 0)
            {
                var uploadfolder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(uploadfolder);
                var filename = Guid.NewGuid().ToString() + "_" + image.FileName;
                var filepath = Path.Combine(uploadfolder, filename);
                using (var fileStream = new FileStream(filepath, FileMode.Create))
                {
                    await image.CopyToAsync(fileStream);
                }
                eventngo.Image = "/images/" + filename;
            }
            else
            {
                eventngo.Image = existingevent.Image; 
            }

            if (ModelState.IsValid)
            {
                _context.Update(eventngo);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Changes Made Successfully";
                return RedirectToAction("Admin", "EventNgoes");
            }

            TempData["Error"] = "Something went wrong";
            return View(eventngo);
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

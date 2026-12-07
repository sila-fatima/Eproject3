using Give_aid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace Give_aid.Controllers
{
    public class GalleryController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public GalleryController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        // USER SIDE: GET /Gallery/Index
        [HttpGet]
        public IActionResult Index()
        {
            var photos = _context.Galleries.Include(g => g.Event).ToList();
            return View(photos);
        }

        // ADMIN SIDE: GET /Gallery/Admin
        [HttpGet]
        public IActionResult Admin()
        {
            var photos = _context.Galleries.Include(g => g.Event).ToList();
            return View(photos);
        }

        // ADMIN SIDE: GET /Gallery/Create  (shows the empty form)
        [HttpGet]
        public IActionResult Create()
        {
            ViewBag.Events = new SelectList(_context.Events.ToList(), "Id", "Title");
            return View();
        }

        // ADMIN SIDE: POST /Gallery/Create  (saves MANY photos)
        [HttpPost]
        public IActionResult Create(Gallery gallery, List<IFormFile> ImageFiles)
        {
            ModelState.Remove("Image");
            ModelState.Remove("Event");

            // keep only real files
            var files = ImageFiles.Where(f => f != null && f.Length > 0).ToList();

            if (files.Count == 0)
            {
                ModelState.AddModelError("Image", "Please upload at least one image.");
            }
            if (gallery.EventId <= 0)
            {
                ModelState.AddModelError("EventId", "Please select an event.");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Events = new SelectList(_context.Events.ToList(), "Id", "Title", gallery.EventId);
                return View(gallery);
            }

            var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(uploadsFolder);

            // one new row in the table for each file
            foreach (var file in files)
            {
                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(file.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    file.CopyTo(fileStream);
                }

                _context.Galleries.Add(new Gallery
                {
                    EventId = gallery.EventId,
                    Image = "/images/" + uniqueFileName
                });
            }

            _context.SaveChanges();

            TempData["Success"] = files.Count + " photo(s) added successfully!";
            return RedirectToAction("Admin");
        }

        // ADMIN SIDE: GET /Gallery/Edit/5  (shows the form for ONE photo)
        [HttpGet]
        public IActionResult Edit(int id)
        {
            var gallery = _context.Galleries.Find(id);
            if (gallery == null)
            {
                TempData["Error"] = "Gallery item not found.";
                return RedirectToAction("Admin");
            }

            ViewBag.Events = new SelectList(_context.Events.ToList(), "Id", "Title", gallery.EventId);
            return View(gallery);
        }

        // ADMIN SIDE: POST /Gallery/Edit  (changes ONE photo)
        [HttpPost]
        public IActionResult Edit(Gallery gallery, IFormFile? ImageFile)
        {
            var existing = _context.Galleries.Find(gallery.Id);
            if (existing == null)
            {
                TempData["Error"] = "Gallery item not found.";
                return RedirectToAction("Admin");
            }

            if (gallery.EventId <= 0)
            {
                ModelState.AddModelError("EventId", "Please select an event.");
                gallery.Image = existing.Image;
                ViewBag.Events = new SelectList(_context.Events.ToList(), "Id", "Title", gallery.EventId);
                return View(gallery);
            }

            existing.EventId = gallery.EventId;

            // only replace the picture if a new file was chosen
            if (ImageFile != null && ImageFile.Length > 0)
            {
                var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(uploadsFolder);

                var uniqueFileName = Guid.NewGuid().ToString() + "_" + Path.GetFileName(ImageFile.FileName);
                var filePath = Path.Combine(uploadsFolder, uniqueFileName);

                using (var fileStream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(fileStream);
                }

                existing.Image = "/images/" + uniqueFileName;
            }

            _context.SaveChanges();

            TempData["Success"] = "Gallery image updated successfully!";
            return RedirectToAction("Admin");
        }

        // ADMIN SIDE: POST /Gallery/Delete
        [HttpPost]
        public IActionResult Delete(int id)
        {
            var gallery = _context.Galleries.Find(id);
            if (gallery == null)
            {
                TempData["Error"] = "Gallery item not found.";
                return RedirectToAction("Admin");
            }

            _context.Galleries.Remove(gallery);
            _context.SaveChanges();

            TempData["Success"] = "Gallery image deleted successfully!";
            return RedirectToAction("Admin");
        }
    }
}
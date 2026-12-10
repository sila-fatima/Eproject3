using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Give_aid.Models;

public class EventNgoesController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public EventNgoesController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }


        public async Task<IActionResult> Index()
        {
        var events = await _context.Events
        .OrderByDescending(e => e.Date)
        .ToListAsync();
        ViewBag.AcceptedCount = await _context.Volunteers
    .Where(v => v.Status == "Accepted")
    .ToListAsync();

        return View(events);
    }

    public async Task<IActionResult> Admin()
    {
        var events = await _context.Events
            .OrderByDescending(e => e.Date)
            .ToListAsync();

        return View(events);
    }



    public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(EventNgo eventngo, IFormFile image)
        {
            ModelState.Remove("Image");
            if (image != null && image.Length > 0)
            {
                var uploadfolder = Path.Combine(_env.WebRootPath, "images");
                Directory.CreateDirectory(uploadfolder);
                var filename = Guid.NewGuid().ToString() + "_" + image.FileName;
                var filepath = Path.Combine(uploadfolder, filename);
                using (var fileStream = new FileStream(filepath, FileMode.Create))
                {
                    image.CopyTo(fileStream);
                }
                eventngo.Image = "/images/" + filename;

            }
            if (ModelState.IsValid)
            {

                _context.Add(eventngo);
                await _context.SaveChangesAsync();
                TempData["Success"] = "Event Added Sucessfully ";
                
                return RedirectToAction("Admin", "EventNgoes");
            }
            TempData["Error"] = "something went Wrong ";
            return View(eventngo);
        }
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var ngoevent = _context.Events.Find(id);
        if (ngoevent == null)
        {
            TempData["Error"] = "Event not found.";
            return RedirectToAction("Admin","EventNgoes");
        }
        return View(ngoevent);
    }



    [HttpPost]
    public IActionResult Edit(EventNgo eventngo, IFormFile? image)
    {
        var existingEvent = _context.Events.Find(eventngo.Id);
        if (existingEvent == null)
        {
            TempData["Error"] = "Event not found.";
            return RedirectToAction("Admin");
        }

        existingEvent.Title = eventngo.Title;
        existingEvent.Description = eventngo.Description;
        existingEvent.Address = eventngo.Address;
        existingEvent.Date = eventngo.Date;
        existingEvent.People = eventngo.People;
        

        if (image != null && image.Length > 0)
        {
            var uploadsFolder = Path.Combine(_env.WebRootPath, "images");
            Directory.CreateDirectory(uploadsFolder);

            var uniqueFileName = Guid.NewGuid().ToString() + "_" + image.FileName;
            var filePath = Path.Combine(uploadsFolder, uniqueFileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                image.CopyTo(fileStream);
            }

            existingEvent.Image = "/images/" + uniqueFileName;
        }

        _context.SaveChanges();
        TempData["Success"] = "Event updated successfully!";
        return RedirectToAction("Admin");
    }

    [HttpPost]
    public async Task<IActionResult> delete(int id)
    {
        var eventngo = await _context.Events.FirstOrDefaultAsync(u => u.Id == id);
        if (eventngo == null)
        {
            TempData["Error"] = "Something Went Wrong.";
            return RedirectToAction("Admin", "EventNgoes");
        }
        _context.Events.Remove(eventngo);
        await _context.SaveChangesAsync();
        TempData["Success"] = "Event deleted successfully.";
        return RedirectToAction("Admin", "EventNgoes");
    }


}



  

  
    


   
   


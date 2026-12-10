using Give_aid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_aid.Controllers
{
    public class NgoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _environment;

        public NgoController(ApplicationDbContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(NGO ngo, IFormFile documentFile)
        {
            ModelState.Remove("Document");

            if (string.IsNullOrWhiteSpace(ngo.Company_Name))
            {
                ModelState.AddModelError("Company_Name", "Please enter company name.");
            }

            if (documentFile == null || documentFile.Length == 0)
            {
                ModelState.AddModelError("Document", "Please upload PDF document.");
            }
            else
            {
                if (Path.GetExtension(documentFile.FileName).ToLower() != ".pdf")
                {
                    ModelState.AddModelError("Document", "Only PDF files are allowed.");
                }
                else if (documentFile.Length > 10 * 1024 * 1024)
                {
                    ModelState.AddModelError("Document", "PDF size must be less than 10 MB.");
                }
                else
                {
                    using (var stream = documentFile.OpenReadStream())
                    {
                        byte[] header = new byte[5];
                        int bytesRead = stream.Read(header, 0, 5);

                        if (bytesRead != 5 ||
                            header[0] != 37 ||
                            header[1] != 80 ||
                            header[2] != 68 ||
                            header[3] != 70 ||
                            header[4] != 45)
                        {
                            ModelState.AddModelError("Document", "Invalid PDF file.");
                        }
                    }
                }
            }

            if (!ModelState.IsValid)
            {
                return View(ngo);
            }

            string folder = Path.Combine(_environment.WebRootPath, "uploads", "NGODocuments");
            Directory.CreateDirectory(folder);

            string fileName = Guid.NewGuid().ToString() + ".pdf";
            string filePath = Path.Combine(folder, fileName);

            using (var fileStream = new FileStream(filePath, FileMode.Create))
            {
                await documentFile.CopyToAsync(fileStream);
            }
            ngo.Document = "/uploads/NGODocuments/" + fileName;

            _context.NGOs.Add(ngo);
            await _context.SaveChangesAsync();
            TempData["SuccessMessageforngo"] = "Your application has been submitted";

            return RedirectToAction("Create");
        }
        public async Task<IActionResult> Index()
        {
            var ngos = await _context.NGOs.ToListAsync();
            return View(ngos);
        }

        [HttpPost]
        public async Task<IActionResult> Accept(int id)
        {
            var ngo = await _context.NGOs.FindAsync(id);
            if (ngo == null) 
            { return NotFound(); }

            ngo.Status = "Accepted";
            await _context.SaveChangesAsync();
            return Ok();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var ngo = await _context.NGOs.FindAsync(id);
            if (ngo != null)
            {
                _context.NGOs.Remove(ngo);
                await _context.SaveChangesAsync();
                TempData["Successdltforngo"] = "Ngo Deleted Succesfully.";
                return RedirectToAction("Index", "Ngo");
            }

            TempData["Error"] = "Something went wrong.";
            return RedirectToAction("Index", "Ngo");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var ngo = await _context.NGOs.FindAsync(id);
            if (ngo == null)
            { return NotFound(); }
            return View(ngo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(NGO ngo)
        {
            if (!ModelState.IsValid) 
            { TempData["Error"] = "Something went wrong.";
                return View(ngo); }

            _context.NGOs.Update(ngo);
            await _context.SaveChangesAsync();
            TempData["Successdltforngo"] = "Record updated successfully.";
            return RedirectToAction("Index");
        }

    }


}

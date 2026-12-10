using Give_aid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_aid.Controllers
{
    public class PartnerController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly IWebHostEnvironment _env;

        public PartnerController(ApplicationDbContext context, IWebHostEnvironment env)
        {
            _context = context;
            _env = env;
        }

        [HttpGet]
        public IActionResult Create() {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public async Task<IActionResult> Create(Partner partner, IFormFile pictureFile, IFormFile nicFiles, IFormFile documentFiles)
        {
            ModelState.Remove("Picture");
            ModelState.Remove("Nic");
            ModelState.Remove("Document");

            if (pictureFile == null)
            {
                ModelState.AddModelError("Picture", "Please upload your picture.");
            }

            if (nicFiles == null)
            {
                ModelState.AddModelError("Nic", "Please upload your NIC picture.");
            }

            if (documentFiles == null)
            {
                ModelState.AddModelError("Document", "Please upload your Income Certificate.");
            }

            if (!ModelState.IsValid)
            {
                return View(partner);
            }

            partner.Picture = partner.Nic = partner.Document = "";
            _context.Partners.Add(partner);
            await _context.SaveChangesAsync();

            string folder = Path.Combine(_env.WebRootPath, "uploads", "Partners", $"partner{partner.Id}");
            Directory.CreateDirectory(folder);
            string webPath = $"/uploads/Partners/partner{partner.Id}";

            async Task<string> SaveFiles(IFormFile file, string prefix)
            {
                string fileName = $"{prefix}_{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";

                using var stream = new FileStream(Path.Combine(folder, fileName), FileMode.Create);
                await file.CopyToAsync(stream);

                return $"{webPath}/{fileName}";
            }

            partner.Picture = await SaveFiles(pictureFile, "pic");
            partner.Nic = await SaveFiles(nicFiles, "nic");
            partner.Document = await SaveFiles(documentFiles, "doc");

            await _context.SaveChangesAsync();

            TempData["SuccessMessageforpartner"] = "Application submitted successfully!";
            return RedirectToAction("Create");
        }
        public async Task<IActionResult> Index()
        {
            var partners = await _context.Partners.ToListAsync();
            return View(partners);
        }


        public async Task<IActionResult> Accept(int id)
        {
            var partner = await _context.Partners.FindAsync(id);
            if (partner == null)
            {
                return NotFound();
            }

            TempData["PartnerId"] = partner.Id;
            TempData["PrefillName"] = partner.Name;
            TempData["PrefillEmail"] = partner.Email;
            TempData["PrefillContact"] = partner.Contact;
            TempData["PrefillRole"] = "Partner";

            return RedirectToAction("RegisterPartner", "Admin");
        }





        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            var partners = await _context.Partners.FindAsync(id);
            if (partners != null)
            {
                _context.Partners.Remove(partners);
                await _context.SaveChangesAsync();
                TempData["Successdltforpartner"] = "Partner Deleted Succesfully.";
                return RedirectToAction("Index", "partner");
            }

            TempData["Error"] = "Something went wrong.";
            return RedirectToAction("Index", "partner");
        }
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var partner = await _context.Partners.FindAsync(id);
            if (partner == null)
            { return NotFound(); }
            return View(partner);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(Partner partner)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Something went wrong.";
                return View(partner);
            }

            _context.Partners.Update(partner);
            await _context.SaveChangesAsync();
            TempData["Successdltforpartner"] = "Record updated successfully.";
            return RedirectToAction("Index");
        }
        [HttpGet]
        public async Task<IActionResult> DocumentPartner(int id)
        {
            var partner = await _context.Partners.FindAsync(id);

            if (partner == null)
            {
                return NotFound();
            }

            return View(partner);
        }
    }
}

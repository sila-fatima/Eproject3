using Give_aid.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_aid.Controllers
{
    public class HelpController : Controller
    {
        private readonly ApplicationDbContext _context;

        public HelpController(ApplicationDbContext context)
        {
            _context = context;
        }
        public IActionResult Create()
        {
            return View();
        }


        [HttpPost]
        public IActionResult Create(Help help)
        {
            if (!ModelState.IsValid)
            {
                return View(help);
            }

            _context.Helps.Add(help);
            _context.SaveChanges();
            TempData["Success"] = "Query Submited Successfully.";

            return RedirectToAction("create","Help");
        }

        public async Task<IActionResult> Index()
        {
            var helps = await _context.Helps.ToListAsync();
            return View(helps);
        }
        public async Task<IActionResult> delete(int id)
        {
            var help = await _context.Helps.FirstOrDefaultAsync(u => u.Id == id);
            if (help == null)
            {
                TempData["Error"] = "Something Went Wrong.";
                return RedirectToAction("Index","Help");
            }
            _context.Helps.Remove(help);
            await _context.SaveChangesAsync();
            TempData["Success"] = "Query deleted successfully.";
            return RedirectToAction("Index","Help");
        }
        [HttpPost]
        public async Task<IActionResult> MarkAnswered(int id)
        {
            var help = await _context.Helps.FirstOrDefaultAsync(u => u.Id == id);
            if (help == null)
            {
                return NotFound();
            }

            help.IsAnswered = true;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Help");
        }
        [HttpPost]
        public async Task<IActionResult> Undo(int id)
        {
            var help = await _context.Helps.FirstOrDefaultAsync(u => u.Id == id);
            if (help == null)
            {
                return NotFound();
            }

            help.IsAnswered = false;
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", "Help");
        }


    }

}


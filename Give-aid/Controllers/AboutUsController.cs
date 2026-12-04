
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Give_aid.Models;

public class AboutUsController : Controller
{
    private readonly ApplicationDbContext _context;

    public AboutUsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: ABOUTUSS
    public async Task<IActionResult> Index()    
    {
        return View(await _context.WebsiteInfo.ToListAsync());
    }

    public async Task<IActionResult> Website()
    {
        var aboutData = await _context.WebsiteInfo.ToListAsync();

        return View(aboutData);
    }

    // GET: ABOUTUSS/Details/5
    public async Task<IActionResult> Details(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var aboutus = await _context.WebsiteInfo
            .FirstOrDefaultAsync(m => m.Id == id);
        if (aboutus == null)
        {
            return NotFound();
        }

        return View(aboutus);
    }

    // GET: ABOUTUSS/Create
    public IActionResult Create()
    {
        return View();
    }

    // POST: ABOUTUSS/Create
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Id,Category,Detail")] AboutUs aboutus)
    {
        if (ModelState.IsValid)
        {
            _context.Add(aboutus);
            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }
        return View(aboutus);
    }

    // GET: ABOUTUSS/Edit/5
    public async Task<IActionResult> Edit(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var aboutus = await _context.WebsiteInfo.FindAsync(id);
        if (aboutus == null)
        {
            return NotFound();
        }
        return View(aboutus);
    }

    // POST: ABOUTUSS/Edit/5
    // To protect from overposting attacks, enable the specific properties you want to bind to.
    // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int? id, [Bind("Id,Category,Detail")] AboutUs aboutus)
    {
        if (id != aboutus.Id)
        {
            return NotFound();
        }

        if (ModelState.IsValid)
        {
            try
            {
                _context.Update(aboutus);
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!AboutUsExists(aboutus.Id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }
            return RedirectToAction(nameof(Index));
        }
        return View(aboutus);
    }

    // GET: ABOUTUSS/Delete/5
    public async Task<IActionResult> Delete(int? id)
    {
        if (id == null)
        {
            return NotFound();
        }

        var aboutus = await _context.WebsiteInfo
            .FirstOrDefaultAsync(m => m.Id == id);
        if (aboutus == null)
        {
            return NotFound();
        }

        return View(aboutus);
    }

    // POST: ABOUTUSS/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int? id)
    {
        var aboutus = await _context.WebsiteInfo.FindAsync(id);
        if (aboutus != null)
        {
            _context.WebsiteInfo.Remove(aboutus);
        }

        await _context.SaveChangesAsync();
        return RedirectToAction(nameof(Index));
    }

    private bool AboutUsExists(int? id)
    {
        return _context.WebsiteInfo.Any(e => e.Id == id);
    }
}


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Give_aid.Models;

public class UserController : Controller
{
    private readonly ApplicationDbContext _context;

    public UserController(ApplicationDbContext context)
    {
        _context = context;
    }

    // GET: Login
    public IActionResult Login()
    {
        return View();
    }

    // POST: Login
    [HttpPost]
    public IActionResult Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(model);
        }

        var user = _context.Users
            .FirstOrDefault(u => u.Email == model.Email);

        if (user != null && model.Password == user.Password)
        {
            HttpContext.Session.SetInt32("UserId", user.Id);
            HttpContext.Session.SetString("UserName", user.Name);
            HttpContext.Session.SetString("UserEmail", user.Email);
            HttpContext.Session.SetString("Contact", user.Contact);
            HttpContext.Session.SetString("UserRole", user.UserRole);

            return RedirectToAction("Index", "Home");
        }
         ViewBag.Error = "Invalid Email or Password";
        return View(model);
    }



public IActionResult Create()
    {
        return View();
    }


    [HttpPost]
    public IActionResult Create(User user)
    {
        if (!ModelState.IsValid)
        {
            return View(user);
        }

        _context.Users.Add(user);
        _context.SaveChanges();

        return RedirectToAction("Login");
    }
    [HttpPost]
    public ActionResult Logout()
    { HttpContext.Session.Clear();
        return RedirectToAction("Index", "Home");
    }
    [HttpGet]
    public IActionResult Edit(int id)
    {
        var user = _context.Users.Find(id);
        return View(user);
    }
    [HttpPost]
    public IActionResult Edit(User user)
    {
        if (!ModelState.IsValid)
        {
            return View(user);
        }
        _context.Users.Update(user);
        _context.SaveChanges();
        HttpContext.Session.SetString("UserName", user.Name);
        HttpContext.Session.SetString("UserEmail", user.Email);
        HttpContext.Session.SetString("Contact", user.Contact);
        return RedirectToAction("Index", "Home");

    }
    public async Task<IActionResult> Userlist()
    {
        var users=await _context.Users.Where(u=>u.UserRole=="User").ToListAsync();
        return View(users);
    }
    [HttpPost]
    public async Task<IActionResult> delete(int id) {
        var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
        if (user == null)
        {
            TempData["Error"] = "User not found.";
            return RedirectToAction("Userlist");
        }
        _context.Users.Remove(user);
        await _context.SaveChangesAsync();
        TempData["Success"] = "User deleted successfully.";
        return RedirectToAction("Userlist");
    }

}



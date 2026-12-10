using Give_aid.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Give_aid.Controllers
{
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        public AdminController(ApplicationDbContext context) {  _context = context; }
        [HttpGet]
        [Route("admin")]
        public IActionResult Login2()
        {
            return View();
        }
        [HttpPost]
        [Route("admin")]
        public IActionResult Login2(LoginViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }
            var user=_context.Users.FirstOrDefault(u=>u.Email==model.Email);
            if (user != null &&model.Password==user.Password && user.UserRole!="user") {
                HttpContext.Session.SetString("UserRole", user.UserRole);
                HttpContext.Session.SetInt32("UserId", user.Id);
                return RedirectToAction("Index", "AdminHome");
            
            }
            ViewBag.Error = "Invalid Email Or Password";
            return View(model);
        }
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction( "Login2","Admin");
        }
        [HttpGet]
        public IActionResult RegisterPartner()
        {
            var user = new User
            {
                Name = TempData["PrefillName"]?.ToString(),
                Email = TempData["PrefillEmail"]?.ToString(),
                Contact = TempData["PrefillContact"]?.ToString(),
                UserRole = TempData["PrefillRole"]?.ToString() ?? "Partner"
            };

            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
       
        public async Task<IActionResult> Register(User user)
        {
            ModelState.Remove("Password");
            if (!ModelState.IsValid) return View("RegisterPartner", user);

            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == user.Email);

            if (existingUser?.UserRole == "Admin")
            {
                TempData["Error"] = "This email belongs to an admin account.";
                return RedirectToAction("Index", "Partner");
            }

            if (existingUser != null)
            {
                existingUser.UserRole = "Partner";
            }
            else
            {
                if (await _context.Users.AnyAsync(u => u.Contact == user.Contact))
                {
                    TempData["Error"] = "This contact number is used by another account.";
                    return RedirectToAction("Index", "Partner");
                }

                user.UserRole = "Partner";
                user.Password = "123456";
                _context.Users.Add(user);
            }

            var partner = await _context.Partners
                .FirstOrDefaultAsync(p => p.Email == user.Email);

            if (partner != null)
            {
                partner.Status = "Accepted";
            }

            await _context.SaveChangesAsync();

           
            return RedirectToAction("Index", "Partner");
        }
        [HttpGet]
        public IActionResult ChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ChangePassword(string email, string existingPassword, string newPassword)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null || user.Password != existingPassword)
            {
                TempData["Error"] = "Invalid email or existing password.";
                return View();
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                TempData["Error"] = "New password must be at least 6 characters long.";
                return View();
            }

            user.Password = newPassword;
            await _context.SaveChangesAsync();

            TempData["SuccessChangepassword"] = "Password updated successfully!";
            return RedirectToAction("Index", "AdminHome");
        }


    }
}

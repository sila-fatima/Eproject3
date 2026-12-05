using Give_aid.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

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
                HttpContext.Session.SetString("UserName", user.Name);
                return RedirectToAction("Index", "AdminHome");
            
            }
            ViewBag.Error = "Invalid Email Or Password";
            return View(model);
        }
        public ActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Admin", "Login2");
        }

    }
}

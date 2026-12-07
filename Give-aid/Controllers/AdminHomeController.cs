using Microsoft.AspNetCore.Mvc;

namespace Give_aid.Controllers
{
    public class AdminHomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

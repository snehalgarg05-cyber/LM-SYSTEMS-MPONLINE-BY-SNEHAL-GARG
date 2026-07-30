using Microsoft.AspNetCore.Mvc;

namespace LMSystem.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

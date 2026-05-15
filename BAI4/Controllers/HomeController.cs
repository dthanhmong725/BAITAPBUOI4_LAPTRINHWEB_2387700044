using Microsoft.AspNetCore.Mvc;

namespace BAI4.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

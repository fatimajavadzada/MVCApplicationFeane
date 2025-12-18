using Microsoft.AspNetCore.Mvc;

namespace MVCApplicationFeane.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

using Microsoft.AspNetCore.Mvc;

namespace MVCApplicationFeane.Controllers
{
    public class MenuController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

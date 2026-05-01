using Microsoft.AspNetCore.Mvc;

namespace airenSite.Controllers
{
    public class ObscureController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}

using airenSite.Data;
using Microsoft.AspNetCore.Mvc;

namespace airenSite.Controllers
{
    public class ObscureController : Controller
    {
        private readonly IAirenReleaseRepository _releaseRepository;

        public ObscureController(IAirenReleaseRepository releaseRepository)
        {
            _releaseRepository = releaseRepository;
        }

        public IActionResult Index()
        {
            var releases = _releaseRepository.GetObscureReleases();
            return View(releases);
        }
    }
}

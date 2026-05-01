using airenSite.Data;
using Microsoft.AspNetCore.Mvc;

namespace airenSite.Controllers
{
    public class MusicController : Controller
    {
        private readonly IAirenReleaseRepository _releaseRepository;

        public MusicController(IAirenReleaseRepository releaseRepository)
        {
            _releaseRepository = releaseRepository;
        }

        public IActionResult Index()
        {
            var releases = _releaseRepository.GetAll();
            return View(releases);
        }

        [Route("Music/{slug}")]
        public IActionResult Details(string slug)
        {
            var release = _releaseRepository.GetBySlug(slug);
            if (release == null) return NotFound();
            return View(release);
        }
    }
}

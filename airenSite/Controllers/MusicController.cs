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
            var releases = _releaseRepository.GetPublicReleases();
            return View(releases);
        }

        [Route("Music/{slug}")]
        public IActionResult Details(string slug)
        {
            var release = _releaseRepository.GetBySlug(slug, includeObscure: false);

            if (release == null)
            {
                // Special rule for PHOBIA: redirect to Obscure if it's the obscure one
                if (slug.Equals("phobia", System.StringComparison.OrdinalIgnoreCase))
                {
                    return RedirectToAction("Index", "Obscure");
                }
                return NotFound();
            }

            return View(release);
        }
    }
}

using airenSite.Data;
using Microsoft.AspNetCore.Mvc;

namespace airenSite.Controllers
{
    [Route("api")]
    [ApiController]
    public class ApiController : ControllerBase
    {
        private readonly IAirenReleaseRepository _releaseRepository;
        private readonly ITerminalLogRepository _logRepository;

        public ApiController(IAirenReleaseRepository releaseRepository, ITerminalLogRepository logRepository)
        {
            _releaseRepository = releaseRepository;
            _logRepository = logRepository;
        }

        [HttpGet("releases")]
        public IActionResult GetReleases([FromQuery] bool includeObscure = false)
        {
            if (includeObscure)
                return Ok(_releaseRepository.GetAll());

            return Ok(_releaseRepository.GetPublicReleases());
        }

        [HttpGet("releases/{slug}")]
        public IActionResult GetRelease(string slug, [FromQuery] bool includeObscure = false)
        {
            var release = _releaseRepository.GetBySlug(slug, includeObscure);
            if (release == null) return NotFound();
            return Ok(release);
        }

        [HttpGet("logs")]
        public IActionResult GetLogs()
        {
            return Ok(_logRepository.GetAll());
        }

        [HttpGet("logs/{slug}")]
        public IActionResult GetLog(string slug)
        {
            var log = _logRepository.GetBySlug(slug);
            if (log == null) return NotFound();
            return Ok(log);
        }
    }
}

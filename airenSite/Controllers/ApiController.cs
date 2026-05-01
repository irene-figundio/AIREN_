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
        public IActionResult GetReleases()
        {
            return Ok(_releaseRepository.GetAll());
        }

        [HttpGet("releases/{slug}")]
        public IActionResult GetRelease(string slug)
        {
            var release = _releaseRepository.GetBySlug(slug);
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

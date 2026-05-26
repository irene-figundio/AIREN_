using airenSite.Data;
using Microsoft.AspNetCore.Mvc;

namespace airenSite.Controllers
{
    public class LogsController : Controller
    {
        private readonly ITerminalLogRepository _logRepository;

        public LogsController(ITerminalLogRepository logRepository)
        {
            _logRepository = logRepository;
        }

        public IActionResult Index()
        {
            var logs = _logRepository.GetPublicLogs();
            return View(logs);
        }

        [Route("Logs/Details/{slug}")]
        public IActionResult Details(string slug)
        {
            var log = _logRepository.GetBySlug(slug);
            if (log == null) return NotFound();
            return View(log);
        }
    }
}

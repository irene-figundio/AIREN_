using airenSite.Models;
using airenSite.Data;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Linq;

namespace airenSite.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly ITerminalLogRepository _logRepository;
        private readonly IAirenReleaseRepository _releaseRepository;

        public HomeController(ILogger<HomeController> logger, ITerminalLogRepository logRepository, IAirenReleaseRepository releaseRepository)
        {
            _logger = logger;
            _logRepository = logRepository;
            _releaseRepository = releaseRepository;
        }

        public IActionResult Index()
        {
            var logs = _logRepository.GetPublicLogs();
            return View(logs);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}

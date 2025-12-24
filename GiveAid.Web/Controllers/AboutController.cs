using GiveAid.Application.Interfaces.Logging;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Web.Helpers;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GiveAid.Web.Controllers
{
    public class AboutController : Controller
    {
        private readonly IAboutSectionService _aboutSectionService;
        private readonly IAppLogger<HomeController> _logger;

        public AboutController
            (
            IAboutSectionService aboutSectionService,
            IAppLogger<HomeController> logger
            )

        {
            _aboutSectionService = aboutSectionService;
            _logger = logger;
        }

        // GET: /About
        public async Task<IActionResult> Index()
        {
            _logger.LogInformation("About page visited.");
            var sections = await _aboutSectionService.GetActiveAsync(); // CORRECT: returns AboutSectionDto
                return View(sections);
        }


        // GET: /About/Details/{key}
        public async Task<IActionResult> Details(string key)
        {
            if (string.IsNullOrEmpty(key))
                return BadRequest();

            var section = await _aboutSectionService.GetByKeyAsync(key); // CORRECT: returns AboutSectionDto
            if (section == null) return NotFound();

            return View(section);
        }

    }
}

using GiveAid.Application.Interfaces.Services;
using GiveAid.Application.ViewModels;
using GiveAid.Infrastructure.Services;
using GiveAid.Web.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace GiveAid.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;
        private readonly IGalleryService _galleryService;
        private readonly IProgramEventService _eventService;
        private readonly IPartnerCompanyService _companyService;
        private readonly INgoService _ngoservice;
        private readonly ICacheService _cacheService;

        public HomeController(
            ILogger<HomeController> logger,
            IGalleryService galleryService,
            IProgramEventService eventService,
            IPartnerCompanyService companyService,
            INgoService ngoservice,
            ICacheService cacheService
            )
        {
            _logger = logger;
            _galleryService = galleryService;
            _eventService = eventService;
            _companyService = companyService;
            _ngoservice = ngoservice;
            _cacheService = cacheService;
        }

        public async Task<IActionResult> Index()
        {
            const string cacheKey = "home_page_view_model";

            try
            {
                // 1. Try cache
                var cachedModel = await _cacheService
                    .GetAsync<HomePageViewModel>(cacheKey);

                if (cachedModel != null)
                    return View(cachedModel);

                // 2. Load from services
                var model = new HomePageViewModel
                {
                    GalleryItems = await _galleryService.GetAllAsync(),
                    Events = await _eventService.GetAllAsync(),
                    Companies = await _companyService.GetAllAsync(),
                    Ngos = await _ngoservice.GetAllAsync(),
                };

                // 3. Store in cache
                await _cacheService.SetAsync(
                    cacheKey,
                    model,
                    TimeSpan.FromMinutes(20)
                );

                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading home page data");
                ViewBag.StatusCode = 500;
                ViewBag.ErrorMessage = "Something went wrong while processing your request.";
                return RedirectToAction("StatusCode", "Error");
            }

        }
    }
}

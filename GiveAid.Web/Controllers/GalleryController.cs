using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Controllers
{
    public class GalleryController : Controller
    {
        private readonly IGalleryService _galleryService;

        public GalleryController(IGalleryService galleryService)
        {
            _galleryService = galleryService;
        }

        public async Task<IActionResult> Index()
        {
            var items = await _galleryService.GetAllAsync();
            return View(items);
        }
    }
}

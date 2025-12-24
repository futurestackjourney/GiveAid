using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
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

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Create(GalleryCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            await _galleryService.CreateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var item = await _galleryService.GetByIdAsync(id);
            if (item == null) return NotFound();

            return View(new GalleryUpdateDto
            {
                Id = item.Id,
                Caption = item.Caption
            });
        }

        [HttpPost]
        public async Task<IActionResult> Edit(GalleryUpdateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            await _galleryService.UpdateAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        //DELETE GALLEY
        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var cause = await _galleryService.GetByIdAsync(id);
            if (cause == null) return NotFound();

            return View(cause);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _galleryService.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

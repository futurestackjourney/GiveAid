using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class DonationCauseController : Controller
    {
        private readonly IDonationCauseService _service;

        public DonationCauseController(IDonationCauseService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var causes = await _service.GetActiveAsync();
            return View(causes);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(DonationCauseDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _service.AddAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        public async Task<IActionResult> Edit(int id)
        {
            var cause = await _service.GetByIdAsync(id);
            if (cause == null) return NotFound();

            var dto = new DonationCauseDto
            {
                Name = cause.Name,
                Description = cause.Description
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, DonationCauseDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _service.UpdateAsync(id, dto);
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var cause = await _service.GetByIdAsync(id);
            if (cause == null) return NotFound();

            return View(cause);
        }

        //[HttpPost, ActionName("Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _service.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }
    }
}

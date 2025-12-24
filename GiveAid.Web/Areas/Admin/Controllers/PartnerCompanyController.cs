using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class PartnerCompanyController : Controller
    {
        private readonly IPartnerCompanyService _companyService;

        public PartnerCompanyController(IPartnerCompanyService companyService)
        {
            _companyService = companyService;
        }

        // INDEX
        public async Task<IActionResult> Index()
        {
            var companies = await _companyService.GetAllAsync();
            return View(companies);
        }

        // CREATE
        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(PartnerCompanyCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _companyService.AddAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
            }
        }

        // EDIT
        public async Task<IActionResult> Edit(int id)
        {
            var company = await _companyService.GetByIdAsync(id);
            if (company == null) return NotFound();

            var dto = new PartnerCompanyUpdateDto
            {
                Id = company.Id,
                Name = company.Name,
                Description = company.Description,
                OldLogoUrl = company.LogoUrl,
                IsDeleted = company.IsDeleted
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, PartnerCompanyUpdateDto dto)
        {
            if (id != dto.Id) return BadRequest();
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _companyService.UpdateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
            }
        }


        [HttpGet]
        public async Task<IActionResult> Delete(int id)
        {
            var cause = await _companyService.GetByIdAsync(id);
            if (cause == null) return NotFound();

            return View(cause);
        }

        //[HttpPost, ActionName("Delete")]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            await _companyService.SoftDeleteAsync(id);
            return RedirectToAction(nameof(Index));
        }

        //// SOFT DELETE
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    await _companyService.SoftDeleteAsync(id);
        //    return RedirectToAction(nameof(Index));
        //}
    }
}

using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Controllers
{
    [Authorize(Roles = "Admin")]
      
    public class NgoController : Controller
    {
        //private readonly INgoService _ngoService;
        //private readonly IImageService _imageService;

        //public NgoController(INgoService ngoService, IImageService imageService)
        //{
        //    _ngoService = ngoService;
        //    _imageService = imageService;
        //}

        //// GET: /Ngo
        //public async Task<IActionResult> Index()
        //{
        //    var ngos = await _ngoService.GetActiveNgosAsync();
        //    return View(ngos);
        //}

        //// GET: /Ngo/Create
        //public IActionResult Create()
        //{
        //    return View();
        //}

        //// POST: /Ngo/Create
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Create(Ngo ngo, IFormFile LogoFile)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        if (LogoFile != null)
        //        {
        //            ngo.LogoUrl = await _imageService.UploadAsync(LogoFile, "ngo-images");
        //        }

        //        await _ngoService.AddAsync(ngo);
        //        return RedirectToAction(nameof(Index));
        //    }
        //    return View(ngo);
        //}

        //// GET: /Ngo/Edit/5
        //public async Task<IActionResult> Edit(int id)
        //{
        //    var ngo = await _ngoService.GetByIdAsync(id);
        //    if (ngo == null) return NotFound();
        //    return View(ngo);
        //}

        //// POST: /Ngo/Edit/5
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> Edit(int id, Ngo ngo, IFormFile LogoFile)
        //{
        //    if (id != ngo.Id) return BadRequest();

        //    if (!ModelState.IsValid)
        //        return View(ngo);

        //    var existingNgo = await _ngoService.GetByIdAsync(id);

        //    if (existingNgo == null)
        //        return NotFound();

        //    // If a new image is uploaded → replace old one
        //    if (LogoFile != null)
        //    {
        //        ngo.LogoUrl = await _imageService.UpdateAsync(
        //            LogoFile,
        //            existingNgo.LogoUrl,
        //            "ngo-images"
        //        );
        //    }
        //    else
        //    {
        //        ngo.LogoUrl = existingNgo.LogoUrl; // Keep old image
        //    }

        //    await _ngoService.UpdateAsync(ngo);

        //    return RedirectToAction(nameof(Index));
        //}


        //// GET: /Ngo/Delete/5
        //public async Task<IActionResult> Delete(int id)
        //{
        //    var ngo = await _ngoService.GetByIdAsync(id);
        //    if (ngo == null) return NotFound();
        //    return View(ngo);
        //}

        //// POST: /Ngo/Delete/5
        //[HttpPost, ActionName("Delete")]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> DeleteConfirmed(int id)
        //{
        //    var ngo = await _ngoService.GetByIdAsync(id);

        //    if (ngo?.LogoUrl != null)
        //        await _imageService.DeleteAsync(ngo.LogoUrl);

        //    await _ngoService.SoftDeleteAsync(id);

        //    return RedirectToAction(nameof(Index));
        //}

    }
}

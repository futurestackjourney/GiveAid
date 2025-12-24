using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Application.DTOs.Query;

namespace GiveAid.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class QueryController : Controller
    {
        private readonly IQueryService _service;

        public QueryController(IQueryService service)
        {
            _service = service;
        }

        public async Task<IActionResult> Index()
        {
            var queries = await _service.GetAllAsync();
            return View(queries);
        }

        public async Task<IActionResult> Detail(int id)
        {
            var dto = await _service.GetByIdAsync(id);
            if (dto == null) return NotFound();
            return View(dto);
        }

        [HttpGet]
        public async Task<IActionResult> Reply(int id)
        {
            var q = await _service.GetByIdAsync(id);
            if (q == null) return NotFound();

            return View(new QueryReplyAdminDto { Id = id });
        }

        [HttpPost]
        public async Task<IActionResult> Reply(QueryReplyAdminDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            await _service.ReplyAsync(dto);
            return RedirectToAction(nameof(Index));
        }

        //DELETE METHOD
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

        //[HttpPost]
        //public async Task<IActionResult> Delete(int id)
        //{
        //    await _service.SoftDeleteAsync(id);
        //    return RedirectToAction(nameof(Index));
        //}
    }
}

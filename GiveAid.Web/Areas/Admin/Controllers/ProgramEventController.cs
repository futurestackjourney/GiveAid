using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GiveAid.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ProgramEventController : Controller
    {
        private readonly IProgramEventService _service;
        private readonly IUnitOfWork _unitOfWork;

        public ProgramEventController(IProgramEventService service, IUnitOfWork unitOfWork)
        {
            _service = service;
            _unitOfWork = unitOfWork;
        }

        public async Task<IActionResult> Index()
        {
            var events = await _service.GetAllAsync();
            return View(events);
        }

        public IActionResult Create() => View();

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(ProgramEventCreateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _service.AddAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
            }
        }

        public async Task<IActionResult> Edit(int id)
        {
            var evt = await _service.GetByIdAsync(id);
            if (evt == null) return NotFound();

            var dto = new ProgramEventUpdateDto
            {
                Id = evt.Id,
                Title = evt.Title,
                Description = evt.Description,
                EventDate = evt.EventDate,
                OldImageUrl = evt.ImageUrl,
                IsDeleted = evt.IsDeleted
            };

            return View(dto);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, ProgramEventUpdateDto dto)
        {
            if (!ModelState.IsValid) return View(dto);

            try
            {
                await _service.UpdateAsync(dto);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", ex.Message);
                return View(dto);
            }
        }


        //for intersted user 
        public async Task<IActionResult> InterestedUsers(int eventId)
        {
            var list = await _unitOfWork.ProgramEventInterests.GetByEventIdAsync(eventId);

            var vm = list.Select(i => new ProgramEventInterestAdminDto
            {
                UserName = i.User.FullName,
                Email = i.User.Email,
                JoinedAt = i.CreatedAt
            }).ToList();

            ViewBag.EventId = eventId;
            return View(vm);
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

    }
}

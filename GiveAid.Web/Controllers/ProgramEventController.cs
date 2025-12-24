using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Controllers
{
    public class ProgramEventController : Controller
    {
        private readonly IProgramEventService _service;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IProgramEventService _programEventService;

        public ProgramEventController
            (IProgramEventService service, 
            UserManager<ApplicationUser> userManager,
             IProgramEventService programEventService)
        {
            _service = service;
            _userManager = userManager;
            _programEventService = programEventService;
        }

        public async Task<IActionResult> Index()
        {
            var events = await _service.GetAllAsync();
            return View(events);
        }

        //for user interest
        [Authorize]
        [HttpPost]
        public async Task<IActionResult> SendInterest(int eventId)
        {
            var userId = _userManager.GetUserId(User);

            var success = await _programEventService.SendInterestAsync(userId, eventId);

            if (!success)
                TempData["warning"] = "You already showed interest.";
            else
                TempData["success"] = "Your interest was submitted.";

            return RedirectToAction("Index", new { id = eventId });
        }
    }

}

using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Controllers
{
    [Authorize]
    public class InviteFriendController : Controller
    {
        private readonly IInviteFriendService _inviteFriendService;

        public InviteFriendController(IInviteFriendService inviteFriendService)
        {
            _inviteFriendService = inviteFriendService;
        }

        [HttpGet]
        public IActionResult Invite()
        {
            return View(new InviteFriendDto());
        }

        [HttpPost]
        public async Task<IActionResult> Invite(InviteFriendDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var userName = User.Identity?.Name ?? "A GiveAid User";

            await _inviteFriendService.InviteAsync(userName, dto);

            TempData["success"] = "Invitation sent successfully!";
            return RedirectToAction("Invite");
        }
    }
}

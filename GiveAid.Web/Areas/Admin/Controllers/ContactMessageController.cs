using GiveAid.Application.Interfaces.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class ContactMessageController : Controller
    {

        private readonly IContactMessageService _contactService;

        public ContactMessageController(IContactMessageService contactService)
        {
            _contactService = contactService;
        }
        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AdminMessages()
        {
            var messages = await _contactService.GetAllMessagesAsync();
            return View(messages);
        }

        [HttpPost]
        public async Task<IActionResult> Respond(int id, string response)
        {
            await _contactService.RespondToMessageAsync(id, response);
            TempData["success"] = "Response sent successfully!";
            return RedirectToAction("AdminMessages");
        }
    }
}

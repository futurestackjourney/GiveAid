using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Controllers
{
    public class ContactController : Controller
    {
        private readonly IContactMessageService _contactService;

        public ContactController(IContactMessageService contactService)
        {
            _contactService = contactService;
        }

        // User view
        public IActionResult Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Submit(ContactMessageDto dto)
        {
            if (!ModelState.IsValid)
                return View("Index", dto);

            await _contactService.SubmitMessageAsync(dto);
            //TempData["success"] = "Your message has been sent!";

            TempData["ModalType"] = "success";
            TempData["ModalTitle"] = "Message Sent";
            TempData["ModalMessage"] = "We have received your message and will respond within 24-48 hours.";
            return RedirectToAction("Index");
        }

        // Admin panel
        //public async Task<IActionResult> AdminMessages()
        //{
        //    var messages = await _contactService.GetAllMessagesAsync();
        //    return View(messages);
        //}

        //[HttpPost]
        //public async Task<IActionResult> Respond(int id, string response)
        //{
        //    await _contactService.RespondToMessageAsync(id, response);
        //    TempData["success"] = "Response sent successfully!";
        //    return RedirectToAction("AdminMessages");
        //}
    }
}

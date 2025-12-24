using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Controllers
{
    [Authorize]
    public class QueryController : Controller
    {
        private readonly IQueryService _queryService;
        private readonly UserManager<ApplicationUser> _userManager;

        public QueryController(IQueryService queryService, UserManager<ApplicationUser> userManager)
        {
            _queryService = queryService;
            _userManager = userManager;
        }

        public async Task<IActionResult> Index()
        {
            var userId = _userManager.GetUserId(User)!;
            var queries = await _queryService.GetUserQueriesAsync(userId);

            return View(queries);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(QueryCreateDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var userId = _userManager.GetUserId(User)!;

            await _queryService.CreateAsync(userId, dto);


            TempData["ModalType"] = "success";
            TempData["ModalTitle"] = "Query Sent";
            TempData["ModalMessage"] = "We have received your message and will respond within 24-48 hours.";
            return RedirectToAction(nameof(Index));
        }
    }
}

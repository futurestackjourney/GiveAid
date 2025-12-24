using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace GiveAid.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = "Admin")]
    public class DonationController : Controller
    {
        private readonly IDonationService _donationService;
        private readonly IDonationCauseService _causeService;
        private readonly UserManager<ApplicationUser> _userManager;

        public DonationController(
            IDonationService donationService,
            IDonationCauseService causeService,
             UserManager<ApplicationUser> userManager
            )
        {
            _donationService = donationService;
            _causeService = causeService;
            _userManager = userManager;
        }

        // GET: /Admin/Donation/Index
        public async Task<IActionResult> Index(
            DateTime? startDate,
            DateTime? endDate,
            string? userName,
            int? causeId)
        {
            var donations = await _donationService.GetFilteredAsync(startDate, endDate, userName, causeId);
            var causes = await _causeService.GetActiveAsync();

            var vm = new AdminDonationFilter
            {
                Donations = donations,
                Causes = causes.ToList(),
                StartDate = startDate,
                EndDate = endDate,
                UserName = userName,
                CauseId = causeId
            };

            // If AJAX, return partial HTML (table only)
            if (Request.Headers["X-Requested-With"] == "XMLHttpRequest")
                return PartialView("_DonationTablePartial", vm); // Create this partial for table body

            return View(vm);
        }

    }
}

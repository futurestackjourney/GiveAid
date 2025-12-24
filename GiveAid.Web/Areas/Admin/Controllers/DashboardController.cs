using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Logging;
using GiveAid.Application.ViewModels;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using GiveAid.Web.Controllers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Web.Areas.Admin.Controllers
{
    [Authorize(Roles = "Admin")]
    [Area("Admin")]
    public class DashboardController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IUnitOfWork _uow;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IAppLogger<DashboardController> _logger;

        public DashboardController(
            AppDbContext context, 
            IUnitOfWork uow, UserManager<ApplicationUser> 
            userManager,
            IAppLogger<DashboardController> logger)
        {
            _context = context;
            _uow = uow;
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            try
            {
                var vm = new AdminDashboardViewModel();

                // 1) Users
                vm.TotalUsers = await _userManager.Users.CountAsync();

                // 2) NGOs
                // Assumes you have a DbSet<Ngo> named 'Ngos' in AppDbContext
                vm.TotalNGOs = await _context.Set<Ngo>().CountAsync();

                // 3) Sponsors (PartnerCompanies)
                vm.TotalSponsors = await _context.Set<PartnerCompany>().CountAsync();

                // 4) Donations count & amount — attempt both common field names (Amount, Price)
                vm.TotalDonations = await _context.Set<Donation>().CountAsync();

                decimal totalDonationAmount = 0m;
                if (await _context.Set<Donation>().AnyAsync())
                {
                    try
                    {
                        // Try common property "Amount"
                        totalDonationAmount = await _context.Set<Donation>().SumAsync(d => EF.Property<decimal>(d, "Amount"));
                    }
                    catch
                    {
                        try
                        {
                            // fallback to "Price"
                            totalDonationAmount = await _context.Set<Donation>().SumAsync(d => EF.Property<decimal>(d, "Price"));
                        }
                        catch
                        {
                            totalDonationAmount = 0m;
                        }
                    }
                }
                vm.TotalDonationAmount = totalDonationAmount;

                // 5) Users by country (Country is optional)
                var usersQuery = _userManager.Users.AsQueryable();

                var usersByCountry = await usersQuery
                    .Where(u => EF.Property<string>(u, "Country") != null)
                    .GroupBy(u => EF.Property<string>(u, "Country"))
                    .Select(g => new UsersByCountryDto
                    {
                        Country = g.Key,
                        Count = g.Count()
                    })
                    .OrderByDescending(x => x.Count)
                    .ToListAsync();

                vm.UsersByCountry = usersByCountry;

                // 6) Upcoming events — use ProgramEvents table (future events), take next 5
                var upcoming = await _context.Set<ProgramEvent>()
                    .Where(e => EF.Property<DateTime>(e, "EventDate") >= DateTime.UtcNow)
                    .OrderBy(e => EF.Property<DateTime>(e, "EventDate"))
                    .Select(e => new UpcomingEventDto
                    {
                        Id = EF.Property<int>(e, "Id"),
                        Title = EF.Property<string>(e, "Title"),
                        EventDate = EF.Property<DateTime>(e, "EventDate")
                    })
                    .Take(5)
                    .ToListAsync();

                vm.UpcomingEvents = upcoming;

                // 7) Simple monthly user growth example (last 6 months)
                var now = DateTime.UtcNow;
                var months = Enumerable.Range(0, 6)
                                       .Select(i => now.AddMonths(-5 + i))
                                       .ToList();

                vm.UserGrowthLabels = months.Select(m => m.ToString("MMM")).ToList();

                var userCounts = new List<int>();
                foreach (var month in months)
                {
                    var start = new DateTime(month.Year, month.Month, 1);
                    var end = start.AddMonths(1);

                    var count = await usersQuery
                        .Where(u => EF.Property<DateTime>(u, "CreatedAt") >= start && EF.Property<DateTime>(u, "CreatedAt") < end)
                        .CountAsync();

                    userCounts.Add(count);
                }

                vm.UserGrowthMonthly = userCounts;

                return View(vm);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in Admin Dashboard Index");

                ViewBag.StatusCode = 500;
                ViewBag.ErrorMessage = "Something went wrong while processing your request.";

                return View("StatusCode", "Error"); 
            }
        }


    }
}

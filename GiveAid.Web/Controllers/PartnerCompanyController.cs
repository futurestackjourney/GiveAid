using GiveAid.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;

namespace GiveAid.Web.Controllers
{
    public class PartnerCompanyController : Controller
    {
        private readonly IPartnerCompanyService _companyService;

        public PartnerCompanyController(IPartnerCompanyService companyService)
        {
            _companyService = companyService;
        }

        // -------------------------------
        // LIST / INDEX (only active companies)
        // -------------------------------
        public async Task<IActionResult> Index()
        {
            // Only fetch active (non-deleted) companies
            var companies = await _companyService.GetAllAsync();
            return View(companies);
        }

        // -------------------------------
        // DETAILS (optional)
        // -------------------------------
        public async Task<IActionResult> Details(int id)
        {
            var company = await _companyService.GetByIdAsync(id);
            if (company == null || company.IsDeleted) return NotFound();

            return View(company);
        }
    }
}

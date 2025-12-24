using GiveAid.Application.DTOs;
using GiveAid.Domain.Models;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IDonationService
    {
        Task CreateAsync(Donation donation);
        Task<IEnumerable<DonationListDto>> GetAllAsync();
        Task<List<DonationListDto>> GetFilteredAsync(
            DateTime? startDate,
            DateTime? endDate,
            string userName,
            int? causeId);

    }
}

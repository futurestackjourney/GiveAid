using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces
{
    public interface IDonationRepository : IGenericRepository<Donation>
    {
        Task<IEnumerable<Donation>> GetDonationsByUserAsync(string userId);
        Task<IEnumerable<Donation>> GetDonationsByCauseAsync(int causeId);
        Task<Donation?> GetDonationWithDetailsAsync(int id); // includes user + cause
        Task<decimal> GetTotalDonationsAsync();
    }
}

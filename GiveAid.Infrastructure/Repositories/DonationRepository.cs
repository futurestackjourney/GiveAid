using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Repositories
{
    public class DonationRepository : GenericRepository<Donation>, IDonationRepository
    {
        private readonly Data.AppDbContext _context;

        public DonationRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public Task<IEnumerable<Donation>> GetDonationsByCauseAsync(int causeId)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<Donation>> GetDonationsByUserAsync(string userId)
        {
            return await _context.Donations
                .Where(d => d.UserId == userId && !d.IsDeleted)
                .ToListAsync();
        }

        public Task<Donation?> GetDonationWithDetailsAsync(int id)
        {
            throw new NotImplementedException();
        }

        public Task<decimal> GetTotalDonationsAsync()
        {
            throw new NotImplementedException();
        }
    }
}

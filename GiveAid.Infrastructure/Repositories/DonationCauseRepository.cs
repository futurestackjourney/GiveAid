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
    public class DonationCauseRepository : GenericRepository<DonationCause>, IDonationCauseRepository
    {
        private readonly AppDbContext _context;

        public DonationCauseRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<DonationCause?> GetByNameAsync(string name)
        {
            return await _context.DonationCauses
                .FirstOrDefaultAsync(dc => dc.Name == name && !dc.IsDeleted);
        }
    }
}

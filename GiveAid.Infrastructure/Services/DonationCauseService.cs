using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Infrastructure.Services
{
    public class DonationCauseService : IDonationCauseService
    {
        private readonly AppDbContext _context;

        public DonationCauseService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<DonationCause>> GetActiveAsync()
        {
            return await _context.DonationCauses
                .Where(x => !x.IsDeleted)
                .ToListAsync();
        }

        public async Task<DonationCause?> GetByIdAsync(int id)
        {
            return await _context.DonationCauses
                .FirstOrDefaultAsync(x => x.Id == id && !x.IsDeleted);
        }

        public async Task AddAsync(DonationCauseDto dto)
        {
            var cause = new DonationCause
            {
                Name = dto.Name,
                Description = dto.Description
            };

            _context.DonationCauses.Add(cause);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, DonationCauseDto dto)
        {
            var cause = await GetByIdAsync(id);
            if (cause == null) return;

            cause.Name = dto.Name;
            cause.Description = dto.Description;

            _context.DonationCauses.Update(cause);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(int id)
        {
            var cause = await GetByIdAsync(id);
            if (cause == null) return;

            cause.IsDeleted = true;
            cause.DeletedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
        }
    }
}

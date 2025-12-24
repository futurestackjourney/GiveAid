using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Infrastructure.Repositories
{
    public class PartnerCompanyRepository : GenericRepository<PartnerCompany>, IPartnerCompanyRepository
    {
        private readonly AppDbContext _context;

        public PartnerCompanyRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        // Get by name (only non-deleted)
        public async Task<PartnerCompany?> GetByNameAsync(string name)
        {
            return await _context.PartnerCompanies
                .FirstOrDefaultAsync(c => c.Name == name && !c.IsDeleted);
        }

        // Get all active (non-deleted)
        public async Task<IEnumerable<PartnerCompany>> GetAllActiveAsync()
        {
            return await _context.PartnerCompanies
                .Where(c => !c.IsDeleted)
                .ToListAsync();
        }

        // Get by Id
        public async Task<PartnerCompany?> GetByIdAsync(int id)
        {
            return await _context.PartnerCompanies
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        // Generic update and add handled by GenericRepository
    }
}

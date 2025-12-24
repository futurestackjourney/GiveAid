using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Repositories
{
    public class ProgramEventRepository : GenericRepository<ProgramEvent>, IProgramEventRepository
    {
        private readonly AppDbContext _context;

        public ProgramEventRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProgramEvent>> GetActiveAsync()
        {
            return await _context.ProgramEvents
                .Where(e => !e.IsDeleted)
                .ToListAsync();
        }

        public async Task<ProgramEvent?> GetByTitleAsync(string title)
        {
            return await _context.ProgramEvents
                .FirstOrDefaultAsync(e => e.Title == title && !e.IsDeleted);
        }
    }
}

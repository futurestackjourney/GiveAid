using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Infrastructure.Repositories
{
    public class QueryRepository : GenericRepository<Query>, IQueryRepository
    {
        private readonly AppDbContext _context;

        public QueryRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Query>> GetUserQueriesAsync(string userId)
        {
            return await _context.Queries
                .Where(x => x.UserId == userId && !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        //FOR ADMIN 
        public async Task<IEnumerable<Query>> GetAllNonDeletedAsync()
        {
            return await _context.Queries
                .Include(q => q.User)
                .Where(q => !q.IsDeleted)
                .OrderByDescending(q => q.CreatedAt)
                .ToListAsync();
        }

        public async Task<Query?> GetWithUserAsync(int id)
        {
            return await _context.Queries
                .Include(q => q.User)
                .FirstOrDefaultAsync(q => q.Id == id && !q.IsDeleted);
        }
    }
}

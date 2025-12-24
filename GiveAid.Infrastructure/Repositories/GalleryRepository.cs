using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GiveAid.Infrastructure.Repositories
{
    public class GalleryRepository : IGalleryRepository
    {
        private readonly AppDbContext _context;
        private readonly DbSet<GalleryItem> _dbSet;

        public GalleryRepository(AppDbContext context)
        {
            _context = context;
            _dbSet = _context.Set<GalleryItem>();
        }

        public async Task<IEnumerable<GalleryItem>> GetAllAsync()
        {
            // You can return all (including deleted)
            // OR exclude deleted entries (recommended)
            return await _dbSet.Where(g => !g.IsDeleted).ToListAsync();
        }

        public async Task<GalleryItem?> GetByIdAsync(int id)
        {
            return await _dbSet.FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task<IEnumerable<GalleryItem>> FindAsync(Expression<Func<GalleryItem, bool>> predicate)
        {
            return await _dbSet.Where(predicate).ToListAsync();
        }

        public async Task AddAsync(GalleryItem entity)
        {
            await _dbSet.AddAsync(entity);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(GalleryItem entity)
        {
            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }

        public async Task SoftDeleteAsync(GalleryItem entity)
        {
            entity.IsDeleted = true;
            entity.DeletedAt = DateTime.UtcNow;

            _dbSet.Update(entity);
            await _context.SaveChangesAsync();
        }
    }
}

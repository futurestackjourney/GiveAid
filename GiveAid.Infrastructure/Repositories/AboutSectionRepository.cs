using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Repositories
{
    public class AboutSectionRepository : GenericRepository<AboutSection>, IAboutSectionRepository
    {
        private readonly AppDbContext _context;

        public AboutSectionRepository(AppDbContext context) : base(context)
        {
            _context = context;
        }

        //public async Task<IEnumerable<AboutSection>> GetAllActiveAsync()
        //{
        //    return await _context.AboutSections
        //        .Where(s => !s.IsDeleted)
        //        .AsNoTracking()
        //        .OrderBy(s => s.Title)
        //        .ToListAsync();
        //}
        public async Task<IEnumerable<AboutSection>> GetAllActiveAsync()
        {
            return await _context.AboutSections
                .Where(s => !s.IsDeleted)
                .Include(s => s.Images.Where(i => !i.IsDeleted))
                .AsNoTracking()
                .OrderBy(s => s.Title)
                .ToListAsync();
        }


        public async Task<IEnumerable<AboutSection>> GetAllDeletedAsync()
        {
            return await _context.AboutSections
                .Where(s => s.IsDeleted)
                .Include(s => s.Images.Where(i => !i.IsDeleted))
                .AsNoTracking()
                .OrderByDescending(s => s.DeletedAt)
                .ToListAsync();
        }

        public async Task<AboutSection?> GetByKeyAsync(string key)
        {
            return await _context.AboutSections
                .FirstOrDefaultAsync(s => s.Key == key && !s.IsDeleted);
        }

        public async Task<AboutSection?> GetWithImagesAsync(int id)
        {
            return await _context.AboutSections
                .Include(s => s.Images.Where(i => !i.IsDeleted))
                .FirstOrDefaultAsync(s => s.Id == id);
        }
        public async Task<IEnumerable<AboutSection>> GetActiveAsync()
        {
            return await _dbSet
                .Where(x => !x.IsDeleted)
                .Include(s => s.Images.Where(i => !i.IsDeleted))
                .ToListAsync();
        }

        public async Task<IEnumerable<AboutSection>> GetActiveWithImagesAsync()
        {
            return await _context.AboutSections
                .Where(s => !s.IsDeleted)
                .Include(s => s.Images.Where(img => !img.IsDeleted))
                .ToListAsync();
        }

        public async Task<AboutSection?> GetByKeyWithImagesAsync(string key)
        {
            return await _context.AboutSections
                .Where(s => !s.IsDeleted && s.Key == key)
                .Include(s => s.Images.Where(img => !img.IsDeleted))
                .FirstOrDefaultAsync();
        }


        //public async Task<AboutSection?> GetByKeyAsync(string key)
        //{
        //    return await _dbSet.FirstOrDefaultAsync(x => x.Key == key && !x.IsDeleted);
        //}
    }
}

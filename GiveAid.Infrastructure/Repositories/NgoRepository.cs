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
    public class NgoRepository : GenericRepository<Ngo>, INgoRepository
    {
        public NgoRepository(AppDbContext context) : base(context)
        {
        }

        // Custom method: Get NGO by Name
        public async Task<Ngo?> GetByNameAsync(string name)
        {
            return await _dbSet.FirstOrDefaultAsync(n => n.Name == name && !n.IsDeleted);
        }

        // Custom method: Get only active NGOs (not soft deleted)
        public async Task<IEnumerable<Ngo>> GetActiveNgosAsync()
        {
            return await _dbSet.Where(n => !n.IsDeleted).AsNoTracking().ToListAsync();
        }
    }
}

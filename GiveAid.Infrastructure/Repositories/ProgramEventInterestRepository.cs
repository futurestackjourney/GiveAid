using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using GiveAid.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

public class ProgramEventInterestRepository
    : GenericRepository<ProgramEventInterest>, IProgramEventInterestRepository
{
    private readonly AppDbContext _context;

    public ProgramEventInterestRepository(AppDbContext context) : base(context)
    {
        _context = context;
    }

    public async Task<bool> ExistsAsync(string userId, int eventId)
    {
        return await _context.ProgramEventInterests
            .AnyAsync(i => i.UserId == userId && i.ProgramEventId == eventId);
    }

    public async Task<IEnumerable<ProgramEventInterest>> GetByEventIdAsync(int eventId)
    {
        return await _context.ProgramEventInterests
            .Where(i => i.ProgramEventId == eventId)
            .Include(i => i.User)
            .ToListAsync();
    }
}

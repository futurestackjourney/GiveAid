using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Infrastructure.Services
{
    public class DonationService : IDonationService
    {
        private readonly AppDbContext _context;
        private readonly ICacheService _cacheService;

        public DonationService(AppDbContext context, ICacheService cacheService)
        {
            _context = context;
            _cacheService = cacheService;

        }

        public async Task CreateAsync(Donation donation)
        {
            _context.Donations.Add(donation);
            await _context.SaveChangesAsync();

            // Invalidate related caches
            await _cacheService.RemoveAsync("donations_all");
            await _cacheService.RemoveAsync("donations_filtered");
        
        }

        public async Task<IEnumerable<DonationListDto>> GetAllAsync()
        {
            const string cacheKey = "donations_all";

            var cached = await _cacheService
                .GetAsync<List<DonationListDto>>(cacheKey);

            if (cached != null)
                return cached;

            var donations = await _context.Donations
                .Include(d => d.User)
                .Include(d => d.Cause)
                .Where(d => !d.IsDeleted)
                .Select(d => new DonationListDto
                {
                    Id = d.Id,
                    Amount = d.Price,
                    DonatedAt = d.DonatedAt,
                    UserName = d.User.FullName,
                    UserEmail = d.User.Email,
                    UserPhone = d.User.PhoneNumber,
                    CauseName = d.Cause.Name,
                    TransactionId = d.TransactionId
                })
                .ToListAsync();

            await _cacheService.SetAsync(
                cacheKey,
                donations,
                TimeSpan.FromMinutes(5)
            );

            return donations;
        }

        //Methods For Admin
        public async Task<List<DonationListDto>> GetFilteredAsync(
    DateTime? startDate,
    DateTime? endDate,
    string userName,
    int? causeId)
        {
            string cacheKey = $"donations_filtered_" +
                              $"{startDate?.ToString("yyyyMMdd")}_{endDate?.ToString("yyyyMMdd")}_{userName}_{causeId}";

            var cached = await _cacheService
                .GetAsync<List<DonationListDto>>(cacheKey);

            if (cached != null)
                return cached;

            var query = _context.Donations
                .Include(d => d.User)
                .Include(d => d.Cause)
                .AsQueryable();

            if (startDate.HasValue)
                query = query.Where(d => d.DonatedAt >= startDate.Value);

            if (endDate.HasValue)
                query = query.Where(d => d.DonatedAt <= endDate.Value);

            if (!string.IsNullOrWhiteSpace(userName))
                query = query.Where(d => d.User.FullName.Contains(userName));

            if (causeId.HasValue)
                query = query.Where(d => d.CauseId == causeId.Value);

            var result = await query
                .Select(d => new DonationListDto
                {
                    Id = d.Id,
                    Amount = d.Price,
                    DonatedAt = d.DonatedAt,
                    UserName = d.User.FullName,
                    UserEmail = d.User.Email,
                    UserPhone = d.User.PhoneNumber,
                    CauseName = d.Cause.Name,
                    TransactionId = d.TransactionId
                })
                .ToListAsync();

            await _cacheService.SetAsync(
                cacheKey,
                result,
                TimeSpan.FromMinutes(3)
            );

            return result;
        }

    }
}

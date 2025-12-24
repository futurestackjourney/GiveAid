using GiveAid.Application.DTOs;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IDonationCauseService
    {
        Task<IEnumerable<DonationCause>> GetActiveAsync();
        Task<DonationCause?> GetByIdAsync(int id);
        Task AddAsync(DonationCauseDto dto);
        Task UpdateAsync(int id, DonationCauseDto dto);
        Task SoftDeleteAsync(int id);
    }
}

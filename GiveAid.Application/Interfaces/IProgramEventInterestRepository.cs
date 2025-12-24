using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces
{
    public interface IProgramEventInterestRepository : IGenericRepository<ProgramEventInterest>
    {
        Task<bool> ExistsAsync(string userId, int eventId);
        Task<IEnumerable<ProgramEventInterest>> GetByEventIdAsync(int eventId);
    }
}

using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces
{
    public interface IDonationCauseRepository : IGenericRepository<DonationCause>
    {
        Task<DonationCause?> GetByNameAsync(string name);
    }
}

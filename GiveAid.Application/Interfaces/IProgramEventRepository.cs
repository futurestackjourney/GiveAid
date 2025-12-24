using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces
{
    public interface IProgramEventRepository : IGenericRepository<ProgramEvent>
    {
        Task<IEnumerable<ProgramEvent>> GetActiveAsync();
        Task<ProgramEvent?> GetByTitleAsync(string title);
    }
}

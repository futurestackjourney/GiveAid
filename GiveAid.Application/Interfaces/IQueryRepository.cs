using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces
{
    public interface IQueryRepository : IGenericRepository<Query>
    {
        Task<IEnumerable<Query>> GetUserQueriesAsync(string userId);

        //FOR ADMIN
        Task<IEnumerable<Query>> GetAllNonDeletedAsync();
        Task<Query?> GetWithUserAsync(int id);
    }
}

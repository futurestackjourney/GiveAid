using GiveAid.Application.DTOs;
using GiveAid.Application.DTOs.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IQueryService
    {
        Task<IEnumerable<QueryListDto>> GetUserQueriesAsync(string userId);
        Task CreateAsync(string userId, QueryCreateDto dto);

        //FOR ADMIN
        Task<IEnumerable<QueryListAdminDto>> GetAllAsync();
        Task<QueryDetailAdminDto?> GetByIdAsync(int id);
        Task ReplyAsync(QueryReplyAdminDto dto);
        Task SoftDeleteAsync(int id);
    }
}

using GiveAid.Application.DTOs;
using GiveAid.Application.DTOs.Query;
using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;

namespace GiveAid.Infrastructure.Services
{
    public class QueryService : IQueryService
    {
        private readonly IUnitOfWork _unitOfWork;

        public QueryService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<QueryListDto>> GetUserQueriesAsync(string userId)
        {
            var data = await _unitOfWork.Queries.GetUserQueriesAsync(userId);

            return data.Select(q => new QueryListDto
            {
                Id = q.Id,
                Subject = q.Subject,
                Message = q.Message,
                AdminReply = q.AdminReply,
                CreatedAt = q.CreatedAt,
                IsResolved = q.IsResolved
            });
        }

        public async Task CreateAsync(string userId, QueryCreateDto dto)
        {
            var query = new Query
            {
                UserId = userId,
                Subject = dto.Subject,
                Message = dto.Message,
            };

            await _unitOfWork.Queries.AddAsync(query);
            await _unitOfWork.SaveAsync();
        }


        //FOR ADMIN

        public async Task<IEnumerable<QueryListAdminDto>> GetAllAsync()
        {
            var queries = await _unitOfWork.Queries.GetAllNonDeletedAsync();

            return queries.Select(q => new QueryListAdminDto
            {
                Id = q.Id,
                Subject = q.Subject,
                CreatedAt = q.CreatedAt,
                IsResolved = q.IsResolved,
                UserName = q.User?.FullName ?? "Unknown"
            });
        }

        public async Task<QueryDetailAdminDto?> GetByIdAsync(int id)
        {
            var q = await _unitOfWork.Queries.GetWithUserAsync(id);
            if (q == null) return null;

            return new QueryDetailAdminDto
            {
                Id = q.Id,
                UserName = q.User?.FullName ?? "",
                UserEmail = q.User?.Email ?? "",
                Subject = q.Subject,
                Message = q.Message,
                AdminReply = q.AdminReply,
                IsResolved = q.IsResolved,
                CreatedAt = q.CreatedAt
            };
        }

        public async Task ReplyAsync(QueryReplyAdminDto dto)
        {
            var q = await _unitOfWork.Queries.GetByIdAsync(dto.Id);
            if (q == null) return;

            q.AdminReply = dto.AdminReply;
            q.IsResolved = true;

            await _unitOfWork.Queries.UpdateAsync(q);
            await _unitOfWork.SaveAsync();
        }

        public async Task SoftDeleteAsync(int id)
        {
            var q = await _unitOfWork.Queries.GetByIdAsync(id);
            if (q == null) return;

            q.IsDeleted = true;
            q.DeletedAt = DateTime.UtcNow;

            await _unitOfWork.Queries.UpdateAsync(q);
            await _unitOfWork.SaveAsync();
        }
    }
}

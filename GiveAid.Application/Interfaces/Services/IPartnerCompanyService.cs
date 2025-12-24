using GiveAid.Application.DTOs;
using GiveAid.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IPartnerCompanyService
    {
        // Get all active companies as DTO
        Task<IEnumerable<PartnerCompanyListDto>> GetAllAsync();

        // Get single company by Id (domain model)
        Task<PartnerCompany?> GetByIdAsync(int id);

        // Add new company
        Task AddAsync(PartnerCompanyCreateDto dto);

        // Update company (including soft delete)
        Task UpdateAsync(PartnerCompanyUpdateDto dto);

        // Soft delete by Id
        Task SoftDeleteAsync(int id);
    }
}

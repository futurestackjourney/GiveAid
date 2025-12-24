using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces
{
    public interface IPartnerCompanyRepository : IGenericRepository<PartnerCompany>
    {
        // Get all active (non-deleted) companies
        Task<IEnumerable<PartnerCompany>> GetAllActiveAsync();

        // Get by name (non-deleted)
        Task<PartnerCompany?> GetByNameAsync(string name);

        // Get by ID (including deleted)
        Task<PartnerCompany?> GetByIdAsync(int id);
    }
}

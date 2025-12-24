using GiveAid.Domain.Models;

namespace GiveAid.Application.Interfaces.Services
{
    public interface INgoService
    {
        Task<IEnumerable<Ngo>> GetAllAsync();
        Task<Ngo?> GetByIdAsync(int id);
        Task AddAsync(Ngo ngo);
        Task UpdateAsync(Ngo ngo);
        Task SoftDeleteAsync(int id);

        // Custom methods
        Task<Ngo?> GetByNameAsync(string name);
        Task<IEnumerable<Ngo>> GetActiveNgosAsync();
    }
}

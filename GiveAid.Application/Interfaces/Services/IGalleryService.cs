using GiveAid.Application.DTOs;
using GiveAid.Domain.Models;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IGalleryService
    {
        Task<IEnumerable<GalleryItem>> GetAllAsync();
        Task<GalleryItem?> GetByIdAsync(int id);

        Task CreateAsync(GalleryCreateDto dto);
        Task UpdateAsync(GalleryUpdateDto dto);
        Task SoftDeleteAsync(int id);
    }
}

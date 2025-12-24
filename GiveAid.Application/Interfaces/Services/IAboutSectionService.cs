using GiveAid.Application.DTOs;
using GiveAid.Application.DTOs.About;
using GiveAid.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IAboutSectionService
    {
        Task<IEnumerable<AboutSectionDto>> GetActiveAsync();
        Task<AboutSectionDto?> GetByKeyAsync(string key);
        //ADMIN FOR 
        Task<IEnumerable<AboutSectionListDto>> GetAllAsync();
        Task<IEnumerable<AboutSectionListDto>> GetDeletedAsync();
        Task<AboutSectionDetailDto?> GetByIdAsync(int id); // includes images
        Task CreateAsync(AboutSectionCreateDto dto);
        Task UpdateAsync(AboutSectionUpdateDto dto);
        Task SoftDeleteAsync(int id);
        Task RestoreAsync(int id);
        Task RemoveImageAsync(int imageId);


    }
}

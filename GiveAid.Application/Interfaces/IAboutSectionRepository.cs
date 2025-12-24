using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces
{
    public interface IAboutSectionRepository : IGenericRepository<AboutSection>
    {
        Task<IEnumerable<AboutSection>> GetActiveWithImagesAsync();
        Task<AboutSection?> GetByKeyWithImagesAsync(string key);

        Task<IEnumerable<AboutSection>> GetActiveAsync();
        //Task<AboutSection?> GetByKeyAsync(string key);
        //FOR ADMIN
        Task<IEnumerable<AboutSection>> GetAllActiveAsync();
        Task<IEnumerable<AboutSection>> GetAllDeletedAsync();
        Task<AboutSection?> GetByKeyAsync(string key);
        Task<AboutSection?> GetWithImagesAsync(int id);
    }
}

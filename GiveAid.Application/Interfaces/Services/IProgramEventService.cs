using GiveAid.Application.DTOs;
using GiveAid.Domain.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IProgramEventService
    {
        Task<IEnumerable<ProgramEventListDto>> GetAllAsync(); // only active
        Task<ProgramEvent?> GetByIdAsync(int id);
        Task AddAsync(ProgramEventCreateDto dto);
        Task UpdateAsync(ProgramEventUpdateDto dto);
        Task SoftDeleteAsync(int id);

        //for user interest event 
        Task<bool> SendInterestAsync(string userId, int eventId);


        //Task<IEnumerable<ProgramEventListDto>> GetAllAsync(); // For admin view
        //Task<IEnumerable<ProgramEvent>> GetActiveAsync(); // For only active events
        //Task<ProgramEvent?> GetByIdAsync(int id);
        //Task AddAsync(ProgramEventCreateDto dto);
        //Task UpdateAsync(ProgramEventUpdateDto dto);
        //Task SoftDeleteAsync(int id);
    }
}

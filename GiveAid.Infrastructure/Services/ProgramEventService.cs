using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Services
{
    public class ProgramEventService : IProgramEventService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly ICacheService _cacheService;

        public ProgramEventService(
            IUnitOfWork unitOfWork, 
            IImageService imageService,
             ICacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _cacheService = cacheService;
        }

        public async Task<IEnumerable<ProgramEventListDto>> GetAllAsync()
        {
            const string cacheKey = "program_events_all";

            // 1. Try cache
            var cached = await _cacheService.GetAsync<IEnumerable<ProgramEventListDto>>(cacheKey);
            if (cached != null)
                return cached;

            // 2. Load from database
            var events = await _unitOfWork.ProgramEvents.GetActiveAsync();
            var result = events.Select(e => new ProgramEventListDto
            {
                Id = e.Id,
                Title = e.Title,
                Description = e.Description,
                EventDate = e.EventDate,
                ImageUrl = e.ImageUrl
            });

            // 3. Store in cache
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(20));

            return result;
        }

        public async Task<ProgramEvent?> GetByIdAsync(int id)
        {
            return await _unitOfWork.ProgramEvents.GetByIdAsync(id);
        }

        public async Task AddAsync(ProgramEventCreateDto dto)
        {
            var exists = await _unitOfWork.ProgramEvents.GetByTitleAsync(dto.Title);
            if (exists != null)
                throw new Exception("Event with this title already exists");

            var newEvent = new ProgramEvent
            {
                Title = dto.Title,
                Description = dto.Description,
                EventDate = dto.EventDate,
                ImageUrl = dto.ImageFile != null ? await _imageService.UploadAsync(dto.ImageFile, "program-events") : null
            };

            await _unitOfWork.ProgramEvents.AddAsync(newEvent);
            await _unitOfWork.SaveAsync();

            // Invalidate cache
            await _cacheService.RemoveAsync("program_events_all");
        }

        public async Task UpdateAsync(ProgramEventUpdateDto dto)
        {
            var existing = await _unitOfWork.ProgramEvents.GetByIdAsync(dto.Id);
            if (existing == null)
                throw new Exception("Event not found");

            existing.Title = dto.Title;
            existing.Description = dto.Description;
            existing.EventDate = dto.EventDate;

            if (dto.ImageFile != null)
            {
                if (!string.IsNullOrEmpty(dto.OldImageUrl))
                    await _imageService.DeleteAsync(dto.OldImageUrl);

                existing.ImageUrl = await _imageService.UploadAsync(dto.ImageFile, "program-events");
            }

            // Soft delete
            existing.IsDeleted = dto.IsDeleted;
            existing.DeletedAt = dto.IsDeleted ? DateTime.UtcNow : null;

            await _unitOfWork.ProgramEvents.UpdateAsync(existing);
            await _unitOfWork.SaveAsync();

            // Invalidate cache
            await _cacheService.RemoveAsync("program_events_all");
        
        }

        public async Task SoftDeleteAsync(int id)
        {
            var existing = await _unitOfWork.ProgramEvents.GetByIdAsync(id);
            if (existing == null) return;

            existing.IsDeleted = true;
            existing.DeletedAt = DateTime.UtcNow;

            await _unitOfWork.ProgramEvents.UpdateAsync(existing);
            await _unitOfWork.SaveAsync();


            // Invalidate cache
            await _cacheService.RemoveAsync("program_events_all");
        }


        //FOR USER INTEREST PROGRAM
        public async Task<bool> SendInterestAsync(string userId, int eventId)
        {
            var eventExists = await _unitOfWork.ProgramEvents.GetByIdAsync(eventId);
            if (eventExists == null)
                throw new Exception("Event not found");

            bool alreadyInterested = await _unitOfWork.ProgramEventInterests.ExistsAsync(userId, eventId);
            if (alreadyInterested)
                return false; // Already sent interest

            var interest = new ProgramEventInterest
            {
                UserId = userId,
                ProgramEventId = eventId
            };

            await _unitOfWork.ProgramEventInterests.AddAsync(interest);
            await _unitOfWork.SaveAsync();

            return true;
        }

    }
}

using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;

namespace GiveAid.Infrastructure.Services
{
    public class GalleryService : IGalleryService
    {
        private readonly IGalleryRepository _galleryRepo;
        private readonly IImageService _imageService;
        private readonly ICacheService _cacheService;

        public GalleryService(IGalleryRepository galleryRepo, IImageService imageService, ICacheService cacheService)
        {
            _galleryRepo = galleryRepo;
            _imageService = imageService;
            _cacheService = cacheService;
        }

        public async Task<IEnumerable<GalleryItem>> GetAllAsync()
        {
            const string cacheKey = "gallery_all";

            // 1. Try cache first
            var cached = await _cacheService.GetAsync<IEnumerable<GalleryItem>>(cacheKey);
            if (cached != null)
                return cached;

            // 2. Load from repository
            var items = await _galleryRepo.GetAllAsync();

            // 3. Store in cache for 20 minutes
            await _cacheService.SetAsync(cacheKey, items, TimeSpan.FromMinutes(20));

            return items;
        }

        public async Task<GalleryItem?> GetByIdAsync(int id)
        {
            return await _galleryRepo.GetByIdAsync(id);
        }

        public async Task CreateAsync(GalleryCreateDto dto)
        {
            var imageUrl = await _imageService.UploadAsync(dto.Image, "gallery");

            var item = new GalleryItem
            {
                ImageUrl = imageUrl,
                Caption = dto.Caption,
                CreatedAt = DateTime.UtcNow
            };

            await _galleryRepo.AddAsync(item);

            // Remove cache
            await _cacheService.RemoveAsync("gallery_all");
        }

        public async Task UpdateAsync(GalleryUpdateDto dto)
        {
            var gallery = await _galleryRepo.GetByIdAsync(dto.Id);
            if (gallery == null) return;

            gallery.Caption = dto.Caption;

            if (dto.Image != null)
            {
                await _imageService.DeleteAsync(gallery.ImageUrl);
                gallery.ImageUrl = await _imageService.UploadAsync(dto.Image, "gallery");
            }

            gallery.UpdatedAt = DateTime.UtcNow;

            await _galleryRepo.UpdateAsync(gallery);

            // Remove cache
            await _cacheService.RemoveAsync("gallery_all");
        }

        public async Task SoftDeleteAsync(int id)
        {
            var gallery = await _galleryRepo.GetByIdAsync(id);
            if (gallery == null) return;

            await _galleryRepo.SoftDeleteAsync(gallery);
            await _cacheService.RemoveAsync("gallery_all");
        }
    }
}

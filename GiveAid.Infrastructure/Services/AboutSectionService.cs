using GiveAid.Application.DTOs;
using GiveAid.Application.DTOs.About;
using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Services
{
    public class AboutSectionService : IAboutSectionService
    {
        private readonly IUnitOfWork _uow;
        private readonly IImageService _imageService;

        public AboutSectionService(IUnitOfWork uow, IImageService imageService)
        {
            _uow = uow;
            _imageService = imageService;
        }

        public async Task<IEnumerable<AboutSectionListDto>> GetAllAsync()
        {
            var list = await _uow.AboutSections.GetAllActiveAsync();
            return list.Select(s => new AboutSectionListDto
            {
                Id = s.Id,
                Key = s.Key,
                Title = s.Title,
                UpdatedAt = s.UpdatedAt,
                ImageCount = s.Images?.Count(i => !i.IsDeleted) ?? 0
            });
        }

        public async Task<IEnumerable<AboutSectionListDto>> GetDeletedAsync()
        {
            var list = await _uow.AboutSections.GetAllDeletedAsync();
            return list.Select(s => new AboutSectionListDto
            {
                Id = s.Id,
                Key = s.Key,
                Title = s.Title,
                UpdatedAt = s.DeletedAt ?? s.UpdatedAt,
                ImageCount = s.Images?.Count(i => !i.IsDeleted) ?? 0
            });
        }

        public async Task<AboutSectionDetailDto?> GetByIdAsync(int id)
        {
            var s = await _uow.AboutSections.GetWithImagesAsync(id);
            if (s == null) return null;

            return new AboutSectionDetailDto
            {
                Id = s.Id,
                Key = s.Key,
                Title = s.Title,
                Content = s.Content,
                UpdatedAt = s.UpdatedAt,
                Images = s.Images?
                    .Where(i => !i.IsDeleted)
                    .Select(i => new AboutSectionImageDto { Id = i.Id, ImageUrl = i.ImageUrl, CreatedAt = i.CreatedAt })
                    .ToList() ?? new List<AboutSectionImageDto>()
            };
        }

        public async Task CreateAsync(AboutSectionCreateDto dto)
        {
            // optional: check duplicate key
            var exists = await _uow.AboutSections.FindAsync(x => x.Key == dto.Key);
            if (exists != null && exists.Any())
                throw new Exception("A section with this key already exists.");

            var section = new AboutSection
            {
                Key = dto.Key,
                Title = dto.Title,
                Content = dto.Content,
                UpdatedAt = DateTime.UtcNow
            };

            // add entity
            await _uow.AboutSections.AddAsync(section);
            await _uow.SaveAsync(); // need id for images

            // handle images
            if (dto.ImageFiles != null && dto.ImageFiles.Length > 0)
            {
                foreach (var file in dto.ImageFiles)
                {
                    var url = await _imageService.UploadAsync(file, "about-sections");
                    var img = new AboutSectionImage
                    {
                        AboutSectionId = section.Id,
                        ImageUrl = url,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _uow.AboutSectionImages.AddAsync(img);
                }
                await _uow.SaveAsync();
            }
        }

        public async Task UpdateAsync(AboutSectionUpdateDto dto)
        {
            var section = await _uow.AboutSections.GetByIdAsync(dto.Id);
            if (section == null) throw new Exception("Section not found");

            section.Key = dto.Key;
            section.Title = dto.Title;
            section.Content = dto.Content;
            section.UpdatedAt = DateTime.UtcNow;

            await _uow.AboutSections.UpdateAsync(section);
            await _uow.SaveAsync();

            // new images
            if (dto.NewImageFiles != null && dto.NewImageFiles.Length > 0)
            {
                foreach (var file in dto.NewImageFiles)
                {
                    var url = await _imageService.UploadAsync(file, "about-sections");
                    var img = new AboutSectionImage
                    {
                        AboutSectionId = section.Id,
                        ImageUrl = url,
                        CreatedAt = DateTime.UtcNow
                    };
                    await _uow.AboutSectionImages.AddAsync(img);
                }
                await _uow.SaveAsync();
            }
        }

        public async Task SoftDeleteAsync(int id)
        {
            var section = await _uow.AboutSections.GetByIdAsync(id);
            if (section == null) return;

            section.IsDeleted = true;
            section.DeletedAt = DateTime.UtcNow;

            await _uow.AboutSections.UpdateAsync(section);
            await _uow.SaveAsync();
        }

        public async Task RestoreAsync(int id)
        {
            var section = await _uow.AboutSections.GetByIdAsync(id);
            if (section == null) return;

            section.IsDeleted = false;
            section.DeletedAt = null;
            section.UpdatedAt = DateTime.UtcNow;

            await _uow.AboutSections.UpdateAsync(section);
            await _uow.SaveAsync();
        }

        public async Task RemoveImageAsync(int imageId)
        {
            var img = await _uow.AboutSectionImages.GetByIdAsync(imageId);
            if (img == null) return;

            // soft-delete image and delete file
            img.IsDeleted = true;
            img.DeletedAt = DateTime.UtcNow;
            await _uow.AboutSectionImages.UpdateAsync(img);
            await _uow.SaveAsync();

            if (!string.IsNullOrEmpty(img.ImageUrl))
                await _imageService.DeleteAsync(img.ImageUrl);
        }

        //FOR USER VIEW

        public async Task<IEnumerable<AboutSectionDto>> GetActiveAsync()
        {
            var sections = await _uow.AboutSections.GetActiveWithImagesAsync();

            return sections.Select(s => new AboutSectionDto
            {
                Id = s.Id,
                Key = s.Key,
                Title = s.Title,
                Content = s.Content,
                ImageUrls = s.Images
                    ?.Where(i => !i.IsDeleted)
                    .Select(i => i.ImageUrl)
                    .ToList() ?? new List<string>()
            });
        }


        public async Task<AboutSectionDto?> GetByKeyAsync(string key)
        {
            var section = await _uow.AboutSections.GetByKeyWithImagesAsync(key);
            if (section == null) return null;

            return new AboutSectionDto
            {
                Id = section.Id,
                Key = section.Key,
                Title = section.Title,
                Content = section.Content,
                ImageUrls = section.Images
                    ?.Where(i => !i.IsDeleted)
                    .Select(i => i.ImageUrl)
                    .ToList() ?? new List<string>()
            };
        }

        //FOR USER 
        //public async Task<IEnumerable<AboutSectionDto>> GetActiveAsync()
        //{
        //    var sections = await _uow.AboutSections.GetActiveAsync();
        //    return sections.Select(x => new AboutSectionDto
        //    {
        //        Id = x.Id,
        //        Key = x.Key,
        //        Title = x.Title,
        //        Content = x.Content,
        //        ImageUrl = x.ImageUrl
        //    });
        //}

        //public async Task<AboutSectionDto?> GetByKeyAsync(string key)
        //{
        //    var section = await _uow.AboutSections.GetByKeyAsync(key);
        //    if (section == null) return null;

        //    return new AboutSectionDto
        //    {
        //        Id = section.Id,
        //        Key = section.Key,
        //        Title = section.Title,
        //        Content = section.Content,
        //        ImageUrl = section.ImageUrl
        //    };
        //}
    }
}

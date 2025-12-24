using GiveAid.Application.Interfaces.Services;
using Microsoft.AspNetCore.Http;
using System;
using System.IO;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Services
{
    public class ImageService : IImageService
    {
        private readonly string _rootPath;

        public ImageService(string rootPath)
        {
            _rootPath = rootPath;
        }

        public async Task<string?> UploadAsync(IFormFile file, string folder)
        {
            if (file == null || file.Length == 0)
                return null;

            string folderPath = Path.Combine(_rootPath, folder);

            if (!Directory.Exists(folderPath))
                Directory.CreateDirectory(folderPath);

            string fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
            string filePath = Path.Combine(folderPath, fileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            return $"/{folder}/{fileName}";
        }

        public async Task<string?> UpdateAsync(IFormFile file, string? oldImage, string folder)
        {
            if (!string.IsNullOrEmpty(oldImage))
            {
                string oldPath = Path.Combine(_rootPath, oldImage.TrimStart('/'));

                if (File.Exists(oldPath))
                    File.Delete(oldPath);
            }

            return await UploadAsync(file, folder);
        }

        public Task DeleteAsync(string? imagePath)
        {
            if (!string.IsNullOrEmpty(imagePath))
            {
                string fullPath = Path.Combine(_rootPath, imagePath.TrimStart('/'));

                if (File.Exists(fullPath))
                    File.Delete(fullPath);
            }

            return Task.CompletedTask;
        }
    }
}

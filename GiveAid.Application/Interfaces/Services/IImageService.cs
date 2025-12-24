using Microsoft.AspNetCore.Http;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IImageService
    {
        Task<string?> UploadAsync(IFormFile file, string folder);
        Task<string?> UpdateAsync(IFormFile file, string? oldImage, string folder);
        Task DeleteAsync(string? imagePath);
    }
}

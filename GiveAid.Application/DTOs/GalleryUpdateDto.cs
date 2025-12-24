using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GiveAid.Application.DTOs
{
    public class GalleryUpdateDto
    {
        public int Id { get; set; }

        public string? Caption { get; set; }

        public IFormFile? Image { get; set; } // Optional new image
    }
}

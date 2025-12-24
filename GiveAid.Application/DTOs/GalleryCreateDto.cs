using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Http;

namespace GiveAid.Application.DTOs;

public class GalleryCreateDto
{
    [Required]
    public IFormFile Image { get; set; }

    public string? Caption { get; set; }
}

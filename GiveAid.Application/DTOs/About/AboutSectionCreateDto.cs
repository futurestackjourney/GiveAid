// AboutSectionCreateDto
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GiveAid.Application.DTOs.About
{
    public class AboutSectionCreateDto
    {
        [Required] public string Key { get; set; } = string.Empty;
        [Required] public string Title { get; set; } = string.Empty;
        public string? Content { get; set; } = string.Empty;

        // multiple files
        public IFormFile[]? ImageFiles { get; set; }
    }
}

// AboutSectionUpdateDto

// AboutSectionListDto


// AboutSectionDetailDto


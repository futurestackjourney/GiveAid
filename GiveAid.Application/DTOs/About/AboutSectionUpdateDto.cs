using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace GiveAid.Application.DTOs.About
{
    public class AboutSectionUpdateDto
    {
        public int Id { get; set; }
        [Required] public string Key { get; set; } = string.Empty;
        [Required] public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;

        public IFormFile[]? NewImageFiles { get; set; }
    }
}


using GiveAid.Application.DTOs.About;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs
{
    public class AboutSectionDto
    {
        public int Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Content { get; set; } = string.Empty;
        //public string? ImageUrl { get; set; }
        public List<string> ImageUrls { get; set; } = new();
    }
}


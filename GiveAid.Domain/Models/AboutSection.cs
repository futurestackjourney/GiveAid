using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Domain.Models
{
    public class AboutSection
    {
        public int Id { get; set; }

        // Page Name: "Mission", "Team", "Achievements", etc.
        public string Key { get; set; } = string.Empty;

        // The full HTML/text content
        public string Content { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public string Title { get; set; } = string.Empty;
        public List<AboutSectionImage> Images { get; set; } = new();
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        //Soft Delete
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs.About
{
    public class AboutSectionListDto
    {
        public int Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public DateTime UpdatedAt { get; set; }
        public int ImageCount { get; set; }
    }
}

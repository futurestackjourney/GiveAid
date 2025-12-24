using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs
{
    public class NgoDto
    {
        [Required(ErrorMessage = "NGO Name is required")]
        public string Name { get; set; } =string.Empty;
        public string? Description { get; set; }

        public IFormFile? LogoFile { get; set; }
    }
}

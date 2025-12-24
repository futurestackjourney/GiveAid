using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace GiveAid.Application.DTOs
{
    public class PartnerCompanyCreateDto
    {
        [Required (ErrorMessage ="Partner Name is required")]
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        [Required(ErrorMessage = "Partner Logo Is required")]
        public IFormFile LogoFile { get; set; } = null!;
    }
}
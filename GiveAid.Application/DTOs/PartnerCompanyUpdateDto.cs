using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace GiveAid.Application.DTOs
{
    public class PartnerCompanyUpdateDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public IFormFile? LogoFile { get; set; }
        public string? OldLogoUrl { get; set; }

        //For Soft Delete
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }
    }
}
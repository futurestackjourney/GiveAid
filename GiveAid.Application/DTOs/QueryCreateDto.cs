using System.ComponentModel.DataAnnotations;

namespace GiveAid.Application.DTOs
{
    public class QueryCreateDto
    {
        [Required]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;
    }
}

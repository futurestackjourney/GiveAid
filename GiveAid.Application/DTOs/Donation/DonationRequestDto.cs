using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs.Donation
{
    public class DonationRequestDto
    {
        [Required]
        [Range(1, 100000, ErrorMessage = "Please select an amount.")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Please select a cause.")]
        public Guid CauseId { get; set; }

        // Payment Fields
        [Required]
        [StringLength(19, ErrorMessage = "Card number must be 16 digits.")]
        public string CardNumber { get; set; } = string.Empty;

        [Required]
        [StringLength(3, MinimumLength = 3)]
        public string CVV { get; set; } = string.Empty;

        [Required]
        [StringLength(5, MinimumLength = 5, ErrorMessage = "Expiry format must be MM/YY")]
        public string Expiry { get; set; } = string.Empty;

        [Required(ErrorMessage = "Card holder name is required")]
        [StringLength(50)]
        public string CardHolderName { get; set; } = string.Empty;
    }
}

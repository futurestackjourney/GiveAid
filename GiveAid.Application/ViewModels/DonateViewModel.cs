using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.ViewModels
{
    public class DonateViewModel
    {
        [Required]
        public int CauseId { get; set; }

        [Required]
        [Range(1, double.MaxValue, ErrorMessage = "Amount must be greater than 0")]
        public decimal Amount { get; set; }

        [Required]
        public string CardHolderName { get; set; }

        [Required]
        [StringLength(19, MinimumLength = 16)]
        public string CardNumber { get; set; }

        [Required]
        [StringLength(5)]
        public string Expiry { get; set; } // MM/YY

        [Required]
        [StringLength(3)]
        public string CVV { get; set; }

        public IEnumerable<DonationCause> Causes { get; set; } = new List<DonationCause>();
    }
}

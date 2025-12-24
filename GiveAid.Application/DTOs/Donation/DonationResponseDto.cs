using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs.Donation
{
    public class DonationResponseDto
    {
        public int DonationId { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string CauseName { get; set; } = string.Empty;
        public decimal Price { get; set; } // matches Donation.Price
        public DateTime DonatedAt { get; set; } // matches Donation.DonatedAt
        public int TransactionId { get; set; } // matches PaymentTransaction.Id
        public string Status { get; set; } = string.Empty;

    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs.Transaction
{
    public class TransactionDto
    {
        public int TransactionId { get; set; } // int
        public int DonationId { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; } = "Success";
        public string MaskedCardNumber { get; set; } = string.Empty;
        public string CardHolderName { get; set; } = string.Empty;
        public string Expiry { get; set; } = string.Empty;
        public DateTime PaidAt { get; set; } // matches model

    }
}

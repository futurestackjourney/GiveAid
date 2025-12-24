using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Domain.Models
{
    public class PaymentTransaction
    {
        public int Id { get; set; }

        //FK
        public int DonationId { get; set; }
        public Donation? Donation { get; set; }

        //FK
        public string UserId { get; set; }
        public ApplicationUser? User { get; set; }

        public decimal Amount { get; set; }
        public string Status { get; set; }

        public string Method { get; set; } = "Card"; // Card/Credit/Debit

        public string CardHolderName { get; set; } = string.Empty;
        public string CardNumber { get; set; } = string.Empty;
        public string Expiry { get; set; } = string.Empty;
        public string CVV { get; set; } = string.Empty;

        public DateTime PaidAt { get; set; } = DateTime.UtcNow;

        //Soft Delete
        public bool IsDeleted { get; set; }
        public DateTime? DeletedAt { get; set; }
    }
}

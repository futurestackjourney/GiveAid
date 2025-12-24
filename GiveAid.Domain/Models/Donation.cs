using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Domain.Models
{
    public class Donation
    {
        public int Id { get; set; }
        public decimal Price { get; set; }

        //Forein key
        public string UserId { get; set; } = string.Empty;
        public ApplicationUser User { get; set; }

        //Forein key to identity user
        public int CauseId { get; set; }
        public DonationCause Cause { get; set; }

        public DateTime DonatedAt { get; set; } = DateTime.Now;

        public string PaymentMethod { get; set; } = "card";

        public string TransactionId { get; set; } = Guid.NewGuid().ToString();

        //For Soft Delete
        public bool IsDeleted { get; set; } = false;
        public DateTime? DeletedAt { get; set; }


    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs
{
    public class DonationListDto
    {
        public int Id { get; set; }
        public decimal Amount { get; set; }
        public DateTime DonatedAt { get; set; }

        public string UserName { get; set; }
        public string UserEmail { get; set; }
        public string UserPhone { get; set; }

        public string CauseName { get; set; }
        public string TransactionId { get; set; }
    }
}

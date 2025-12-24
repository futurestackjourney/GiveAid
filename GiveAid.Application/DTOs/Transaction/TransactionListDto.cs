using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs.Transaction
{
    public class TransactionListDto
    {
        public int Id { get; set; }
        public int DonationId { get; set; }
        public string TransactionStatus { get; set; }
        public decimal Amount { get; set; }
        public string UserName { get; set; }
        public string CardNumberMasked { get; set; }
        public string CardHolderName { get; set; }
        public string Expiry { get; set; }
        public DateTime PaidAt { get; set; }
    }

}

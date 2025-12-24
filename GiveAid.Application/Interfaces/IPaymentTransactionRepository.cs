using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces
{
    public interface IPaymentTransactionRepository
        : IGenericRepository<PaymentTransaction>
    {
        Task<PaymentTransaction?> GetByDonationIdAsync(int donationId);
    }
}

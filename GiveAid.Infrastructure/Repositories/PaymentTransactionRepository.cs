using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Repositories
{
    public class PaymentTransactionRepository
     : GenericRepository<PaymentTransaction>, IPaymentTransactionRepository
    {
        private readonly AppDbContext _context;

        public PaymentTransactionRepository(AppDbContext context)
            : base(context)
        {
            _context = context;
        }

        public async Task<PaymentTransaction?> GetByDonationIdAsync(int donationId)
        {
            return await _context.PaymentTransactions
                .FirstOrDefaultAsync(p =>
                    p.DonationId == donationId && !p.IsDeleted);
        }
    }


}

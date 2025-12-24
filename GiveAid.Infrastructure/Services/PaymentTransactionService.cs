using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Services
{
    public class PaymentTransactionService : IPaymentTransactionService
    {
        private readonly AppDbContext _context;
        private readonly IEmailService _emailService;

        public PaymentTransactionService(AppDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task CreateAsync(PaymentTransaction transaction, string userEmail, string causeName)
        {
            _context.PaymentTransactions.Add(transaction);
            await _context.SaveChangesAsync();

            //  Send receipt AFTER successful save
            await _emailService.SendDonationReceiptEmailAsync(
                userEmail,
                transaction.Amount.ToString("C"),
                causeName
            );
        }
    }

}

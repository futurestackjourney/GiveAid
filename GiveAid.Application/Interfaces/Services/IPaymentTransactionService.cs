using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IPaymentTransactionService
    {
        //Task CreateAsync(PaymentTransaction transaction);
        Task CreateAsync(PaymentTransaction transaction, string userEmail, string causeName);
    }

}

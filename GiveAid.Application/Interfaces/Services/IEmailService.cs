using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IEmailService
    {
        Task SendAccountConfirmationEmailAsync(string toEmail, string confirmationLink);
        Task SendForgotPasswordEmailAsync(string toEmail, string resetLink);
        Task SendInviteFriendEmailAsync(string toEmail, string fromUser, string message);
        Task SendDonationReceiptEmailAsync(string toEmail, string donationAmount, string causeName);
        Task SendContactResponseEmailAsync(string toEmail, string fullName, string responseMessage);

    }
}

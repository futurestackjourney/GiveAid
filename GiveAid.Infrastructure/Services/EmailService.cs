using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Common;
using Microsoft.Extensions.Options;
using System.Net;
using System.Net.Mail;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Services
{
    public class EmailService : IEmailService
    {
        private readonly EmailSettings _settings;

        public EmailService(IOptions<EmailSettings> settings)
        {
            _settings = settings.Value;
        }

        private async Task SendEmailAsync(string toEmail, string subject, string body)
        {
            var client = new SmtpClient(_settings.Host)
            {
                Port = _settings.Port,
                Credentials = new NetworkCredential(_settings.SenderEmail, _settings.Password),
                EnableSsl = _settings.UseSSL
            };

            var message = new MailMessage
            {
                From = new MailAddress(_settings.SenderEmail, _settings.SenderName),
                Subject = subject,
                Body = body,
                IsBodyHtml = true
            };

            message.To.Add(toEmail);

            await client.SendMailAsync(message);
        }

        public Task SendAccountConfirmationEmailAsync(string toEmail, string confirmationLink)
        {
            var body = $@"<h2>Confirm Your Account</h2>
                          <p>Click below to confirm:</p>
                          <a href='{confirmationLink}'>Confirm Email</a>";
            return SendEmailAsync(toEmail, "Confirm Your Account", body);
        }

        public Task SendForgotPasswordEmailAsync(string toEmail, string resetLink)
        {
            var body = $@"<h2>Reset Password</h2>
                          <a href='{resetLink}'>Reset Password</a>";
            return SendEmailAsync(toEmail, "Reset Password", body);
        }

        public Task SendInviteFriendEmailAsync(string toEmail, string fromUser, string message)
        {
            var body = $@"<h2>Your Friend Invited You!</h2>
                          <p>{fromUser} wrote:</p>
                          <blockquote>{message}</blockquote>";
            return SendEmailAsync(toEmail, "Invitation", body);
        }

        public Task SendDonationReceiptEmailAsync(string toEmail, string donationAmount, string causeName)
        {
            var body = $@"<h2>Thanks for donating!</h2>
                          <p>You donated <b>{donationAmount}</b> to <b>{causeName}</b>.</p>";
            return SendEmailAsync(toEmail, "Donation Receipt", body);
        }

        public Task SendContactResponseEmailAsync(string toEmail, string fullName, string responseMessage)
        {
            var body = $@"<h2>Response from GiveAid Support</h2>
                  <p>Hi <b>{fullName}</b>,</p>
                  <p>Thank you for contacting us. Below is our response:</p>
                  <blockquote>{responseMessage}</blockquote>
                  <p>If you have any further questions, feel free to reply.</p>";

            return SendEmailAsync(toEmail, "GiveAid Support Response", body);
        }

    }
}

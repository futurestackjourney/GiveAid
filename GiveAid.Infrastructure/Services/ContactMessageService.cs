using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Services
{
    public class ContactMessageService : IContactMessageService
    {
        private readonly IUnitOfWork _uow;
        private readonly IEmailService _emailService;

        public ContactMessageService(IUnitOfWork uow, IEmailService emailService)
        {
            _uow = uow;
            _emailService = emailService;
        }

        public async Task SubmitMessageAsync(ContactMessageDto dto)
        {
            var message = new ContactMessage
            {
                FullName = dto.FullName,
                Email = dto.Email,
                Message = dto.Message
            };

            await _uow.ContactMessage.AddAsync(message);
            await _uow.SaveAsync();
        }

        public async Task<IEnumerable<ContactMessage>> GetAllMessagesAsync()
        {
            return await _uow.ContactMessage.GetAllAsync();
        }

        public async Task RespondToMessageAsync(int id, string response)
        {
            var msg = await _uow.ContactMessage.GetByIdAsync(id);

            if (msg == null)
                throw new Exception("Message not found");

            msg.IsResponded = true;
            msg.AdminResponse = response;
            msg.RespondedAt = DateTime.UtcNow;

            await _uow.ContactMessage.UpdateAsync(msg);
            await _uow.SaveAsync();

            // Send email to user
            await _emailService.SendContactResponseEmailAsync(
    msg.Email,
    msg.FullName,
    response
);

        }
    }
}

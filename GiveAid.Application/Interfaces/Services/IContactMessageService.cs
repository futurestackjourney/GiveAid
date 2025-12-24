using GiveAid.Application.DTOs;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IContactMessageService
    {
        Task SubmitMessageAsync(ContactMessageDto dto);
        Task<IEnumerable<ContactMessage>> GetAllMessagesAsync();
        Task RespondToMessageAsync(int id, string response);
    }
}

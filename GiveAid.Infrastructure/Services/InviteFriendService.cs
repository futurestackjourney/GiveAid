using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Services
{
    public class InviteFriendService : IInviteFriendService
    {
        private readonly IEmailService _emailService;

        public InviteFriendService(IEmailService emailService)
        {
            _emailService = emailService;
        }

        public async Task InviteAsync(string fromUserName, InviteFriendDto dto)
        {
            await _emailService.SendInviteFriendEmailAsync(
                dto.FriendEmail,
                fromUserName,
                dto.Message
            );
        }
    }
}

using GiveAid.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces.Services
{
    public interface IInviteFriendService
    {
        Task InviteAsync(string fromUserName, InviteFriendDto dto);
    }
}

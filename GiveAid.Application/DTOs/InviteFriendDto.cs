using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs
{
    public class InviteFriendDto
    {
        [Required]
        [EmailAddress(ErrorMessage = "Please Enter a valid email address")]
        public string FriendEmail { get; set; } = string.Empty;
        public string? Message { get; set; }
    }
}

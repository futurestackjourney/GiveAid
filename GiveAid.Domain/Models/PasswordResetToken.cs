using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Domain.Models
{
    public class PasswordResetToken
    {
        public int Id { get; set; }

        [Required]
        public string UserId { get; set; }

        [Required]
        public string Token { get; set; }

        public DateTime ExpireAt { get; set; }

        public bool Used { get; set; } = false;
    }
}

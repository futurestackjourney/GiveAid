using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs.Query
{
    public class QueryReplyAdminDto
    {
        public int Id { get; set; }

        [Required]
        public string AdminReply { get; set; } = string.Empty;
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs.Query
{
    public class QueryDetailAdminDto
    {
        public int Id { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        public string Subject { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;

        public string? AdminReply { get; set; }
        public bool IsResolved { get; set; }

        public DateTime CreatedAt { get; set; }
    }
}

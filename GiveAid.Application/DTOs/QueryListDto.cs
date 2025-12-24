using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs
{
    public class QueryListDto
    {
        public int Id { get; set; }

        public string Subject { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string? AdminReply { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsResolved { get; set; }
    }
}


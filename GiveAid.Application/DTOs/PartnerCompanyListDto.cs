using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.DTOs
{
    public class PartnerCompanyListDto
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        //public IFormFile LogoUrl { get; set; } = null!;
        public string LogoUrl { get; set; } = string.Empty;
    }
}

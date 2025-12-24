using GiveAid.Application.DTOs;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.ViewModels
{
    public class HomePageViewModel
    {
    public IEnumerable<GalleryItem> GalleryItems { get; set; }
        public IEnumerable<ProgramEventListDto> Events { get; set; }
        public IEnumerable<PartnerCompanyListDto> Companies { get; set; }
        public IEnumerable<Ngo> Ngos { get; set; }

    }
}

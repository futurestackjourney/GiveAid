using GiveAid.Application.DTOs;
using GiveAid.Domain.Models;

namespace GiveAid.Application.DTOs
{
    public class AdminDonationFilter
    {
        public List<DonationListDto> Donations { get; set; }
        public List<DonationCause> Causes { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string? UserName { get; set; }
        public int? CauseId { get; set; }
    }
}

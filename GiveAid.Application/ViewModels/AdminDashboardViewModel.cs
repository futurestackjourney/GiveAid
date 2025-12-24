using GiveAid.Application.DTOs;
using GiveAid.Domain.Models;
using Microsoft.EntityFrameworkCore.Diagnostics;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.ViewModels
{
    public class UsersByCountryDto
    {
        public string Country { get; set; }
        public int Count { get; set; }
    }

    public class UpcomingEventDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public DateTime EventDate { get; set; }
    }

    public class AdminDashboardViewModel
    {
        public int TotalUsers { get; set; }
        public int TotalNGOs { get; set; }
        public int TotalSponsors { get; set; }
        public int TotalDonations { get; set; }
        public decimal TotalDonationAmount { get; set; }

        public List<UsersByCountryDto> UsersByCountry { get; set; } = new();
        public List<UpcomingEventDto> UpcomingEvents { get; set; } = new();
        public List<int> UserGrowthMonthly { get; set; } = new(); // simple example for chart
        public List<string> UserGrowthLabels { get; set; } = new();
    }

}

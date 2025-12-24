using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GiveAid.Infrastructure.Data;

namespace GiveAid.Infrastructure.Repositories
{
    public class SupporterRepository : GenericRepository<Supporter>, ISupporterRepository
    {
        public SupporterRepository(AppDbContext context) : base(context)
        {
        }
    }
}

using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GiveAid.Application.Interfaces
{
    public interface IUnitOfWork
    {
        IDonationRepository Donations { get; }
        IPaymentTransactionRepository PaymentTransactions { get; }
        IDonationCauseRepository DonationCauses { get; }
        INgoRepository Ngos { get; }
        IGalleryRepository Galleries { get; }
        IPartnerCompanyRepository PartnerCompanies { get; }
        IProgramEventRepository ProgramEvents { get; }
        IProgramEventInterestRepository ProgramEventInterests { get; }

        IQueryRepository Queries { get; }
        ISupporterRepository Supporters { get; }
        IAboutSectionRepository AboutSections { get; }
        IGenericRepository<AboutSectionImage> AboutSectionImages { get; }
        IContactMessageRepository ContactMessage { get; }


        Task<int> SaveAsync();
    }
}

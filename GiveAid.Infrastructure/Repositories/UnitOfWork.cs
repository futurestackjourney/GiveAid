using GiveAid.Application.Interfaces;
using GiveAid.Domain.Models;
using GiveAid.Infrastructure.Data;
using GiveAid.Infrastructure.Repositories;
//using GiveAid.Application.Interfaces.Repositories;
using System.Threading.Tasks;

namespace GiveAid.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AppDbContext _context;

        public UnitOfWork(AppDbContext context)
        {
            _context = context;

            // Initialize repositories
            Donations = new DonationRepository(_context);
            DonationCauses = new DonationCauseRepository(_context);
            Ngos = new NgoRepository(_context);
            Galleries = new GalleryRepository(_context);
            PartnerCompanies = new PartnerCompanyRepository(_context);
            ProgramEvents = new ProgramEventRepository(_context);
            ProgramEventInterests = new ProgramEventInterestRepository(_context);

            Queries = new QueryRepository(_context);
            Supporters = new SupporterRepository(_context);
            PaymentTransactions = new PaymentTransactionRepository(_context);
            AboutSections = new AboutSectionRepository(_context);
            AboutSectionImages = new GenericRepository<AboutSectionImage>(_context);
            ContactMessage = new ContactMessageRepository(_context);



        }

        // Properties for all repositories
        public IDonationRepository Donations { get; private set; }
        public IDonationCauseRepository DonationCauses { get; private set; }
        public INgoRepository Ngos { get; private set; }
        public IGalleryRepository Galleries { get; private set; }
        public IPartnerCompanyRepository PartnerCompanies { get; private set; }
        public IProgramEventRepository ProgramEvents { get; private set; }
        public IProgramEventInterestRepository ProgramEventInterests { get; private set; }

        public IQueryRepository Queries { get; private set; }
        public ISupporterRepository Supporters { get; private set; }
        public IPaymentTransactionRepository PaymentTransactions { get; private set; }

        public IAboutSectionRepository AboutSections { get; private set; }
        public IGenericRepository<AboutSectionImage> AboutSectionImages { get; private set; }
        public IContactMessageRepository ContactMessage { get; private set; }


        public async Task<int> SaveAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}

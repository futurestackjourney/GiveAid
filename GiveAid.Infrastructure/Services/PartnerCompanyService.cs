using GiveAid.Application.DTOs;
using GiveAid.Application.Interfaces;
using GiveAid.Application.Interfaces.Services;
using GiveAid.Domain.Models;

namespace GiveAid.Infrastructure.Services
{
    public class PartnerCompanyService : IPartnerCompanyService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IImageService _imageService;
        private readonly ICacheService _cacheService;

        public PartnerCompanyService(
            IUnitOfWork unitOfWork, 
            IImageService imageService,
            ICacheService cacheService)
        {
            _unitOfWork = unitOfWork;
            _imageService = imageService;
            _cacheService = cacheService;
        }

        // List all active companies
        public async Task<IEnumerable<PartnerCompanyListDto>> GetAllAsync()
        {
            const string cacheKey = "partner_companies_all";

            // 1. Try cache first
            var cached = await _cacheService.GetAsync<IEnumerable<PartnerCompanyListDto>>(cacheKey);
            if (cached != null)
                return cached;

            // 2. Load from DB
            var companies = await _unitOfWork.PartnerCompanies.GetAllActiveAsync();

            var result = companies.Select(c => new PartnerCompanyListDto
            {
                Id = c.Id,
                Name = c.Name,
                Description = c.Description,
                LogoUrl = c.LogoUrl
            });

            // 3. Store in cache
            await _cacheService.SetAsync(cacheKey, result, TimeSpan.FromMinutes(20));

            return result;
        }

        // Get by Id
        public async Task<PartnerCompany?> GetByIdAsync(int id)
        {
            return await _unitOfWork.PartnerCompanies.GetByIdAsync(id);
        }

        // Add new
        public async Task AddAsync(PartnerCompanyCreateDto dto)
        {
            var exists = await _unitOfWork.PartnerCompanies.GetByNameAsync(dto.Name);
            if (exists != null)
                throw new Exception("Company already exists");

            var company = new PartnerCompany
            {
                Name = dto.Name,
                Description = dto.Description,
                LogoUrl = await _imageService.UploadAsync(dto.LogoFile, "partner-company")
            };

            await _unitOfWork.PartnerCompanies.AddAsync(company);
            await _unitOfWork.SaveAsync();

            // Invalidate cache
            await _cacheService.RemoveAsync("partner_companies_all");
        }

        // Update
        public async Task UpdateAsync(PartnerCompanyUpdateDto dto)
        {
            var company = await _unitOfWork.PartnerCompanies.GetByIdAsync(dto.Id);
            if (company == null)
                throw new Exception("Company not found");

            company.Name = dto.Name;
            company.Description = dto.Description;

            if (dto.LogoFile != null)
            {
                if (!string.IsNullOrEmpty(dto.OldLogoUrl))
                    await _imageService.DeleteAsync(dto.OldLogoUrl);

                company.LogoUrl = await _imageService.UploadAsync(dto.LogoFile, "partner-company");
            }

            // Support soft delete from Edit form
            company.IsDeleted = dto.IsDeleted;
            company.DeletedAt = dto.IsDeleted ? DateTime.UtcNow : null;

            await _unitOfWork.PartnerCompanies.UpdateAsync(company);
            await _unitOfWork.SaveAsync();

            // Invalidate cache
            await _cacheService.RemoveAsync("partner_companies_all");
        }

        // Soft Delete
        public async Task SoftDeleteAsync(int id)
        {
            var company = await _unitOfWork.PartnerCompanies.GetByIdAsync(id);
            if (company != null)
            {
                company.IsDeleted = true;
                company.DeletedAt = DateTime.UtcNow;
                await _unitOfWork.PartnerCompanies.UpdateAsync(company);
                await _unitOfWork.SaveAsync();

                // Invalidate cache
                await _cacheService.RemoveAsync("partner_companies_all");
            }
        }
    }
}

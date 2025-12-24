//using GiveAid.Application.Interfaces;
//using GiveAid.Application.Interfaces.Services;
//using GiveAid.Domain.Models;

//namespace GiveAid.Application.Services
//{
//    public class NgoService : INgoService
//    {
//        private readonly IUnitOfWork _unitOfWork;

//        public NgoService(IUnitOfWork unitOfWork)
//        {
//            _unitOfWork = unitOfWork;
//        }

//        public async Task<IEnumerable<Ngo>> GetAllAsync()
//        {
//            return await _unitOfWork.Ngos.GetAllAsync();
//        }

//        public async Task<Ngo?> GetByIdAsync(int id)
//        {
//            return await _unitOfWork.Ngos.GetByIdAsync(id);
//        }

//        public async Task AddAsync(Ngo ngo)
//        {
//            var existing = await _unitOfWork.Ngos.GetByNameAsync(ngo.Name);
//            if (existing != null)
//                throw new Exception("NGO already exists");

//            await _unitOfWork.Ngos.AddAsync(ngo);
//            await _unitOfWork.SaveAsync();
//        }

//        public async Task UpdateAsync(Ngo ngo)
//        {
//            await _unitOfWork.Ngos.UpdateAsync(ngo);
//            await _unitOfWork.SaveAsync();
//        }

//        public async Task SoftDeleteAsync(int id)
//        {
//            var ngo = await _unitOfWork.Ngos.GetByIdAsync(id);
//            if (ngo != null)
//            {
//                await _unitOfWork.Ngos.SoftDeleteAsync(ngo);
//                await _unitOfWork.SaveAsync();
//            }
//        }

//        public async Task<Ngo?> GetByNameAsync(string name)
//        {
//            return await _unitOfWork.Ngos.GetByNameAsync(name);
//        }

//        public async Task<IEnumerable<Ngo>> GetActiveNgosAsync()
//        {
//            return await _unitOfWork.Ngos.GetActiveNgosAsync();
//        }
//    }

//}

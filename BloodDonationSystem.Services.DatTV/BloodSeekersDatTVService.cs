using BloodDonationSystem.Repositories.DatTV.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BloodDonationSystem.Repositories.DatTV;

namespace BloodDonationSystem.Services.DatTV
{
    public class BloodSeekersDatTVService : IBloodSeekersDatTVService
    {
        private readonly IUnitOfWork _unitOfWork;
        public BloodSeekersDatTVService() => _unitOfWork ??= new UnitOfWork();

        public async Task<List<BloodSeekersDatTv>> GetAllAsync()
        {
            return await _unitOfWork.BloodSeekersDatTvRepository.GetAllAsync();
        }

        public async Task<BloodSeekersDatTv> GetByIdAsync(int id)
        {
            return await _unitOfWork.BloodSeekersDatTvRepository.GetByIdAsync(id);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var bloodSeekers = await _unitOfWork.BloodSeekersDatTvRepository.GetByIdAsync(id);
            return await _unitOfWork.BloodSeekersDatTvRepository.RemoveAsync(bloodSeekers);
        }

        public async Task<int> CreateAsync(BloodSeekersDatTv bloodSeekersDatTv)
        {
            return await _unitOfWork.BloodSeekersDatTvRepository.CreateAsync(bloodSeekersDatTv);
        }

        public async Task<int> UpdateAsync(BloodSeekersDatTv bloodSeekersDatTv)
        {
            return await _unitOfWork.BloodSeekersDatTvRepository.UpdateAsync(bloodSeekersDatTv);
        }

        public async Task<List<BloodSeekersDatTv>> GetAllPaginatedAsync(int pageNumber, int pageSize)
        {
            return await _unitOfWork.BloodSeekersDatTvRepository.GetAllPaginatedAsync(pageNumber, pageSize);
        }

        public async Task<(List<BloodSeekersDatTv> Results, int TotalCount)> SearchWithCountAsync(string? name,
    string? address,
    string? locationType,
    int? bloodGroupId,
    int pageNumber,
    int pageSize)
        {
            return await _unitOfWork.BloodSeekersDatTvRepository.SearchWithCountAsync(name, address, locationType, bloodGroupId, pageNumber, pageSize);
        }
    }
    
}

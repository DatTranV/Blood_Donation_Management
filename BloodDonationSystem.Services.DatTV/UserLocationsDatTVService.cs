using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BloodDonationSystem.Repositories.DatTV;
using BloodDonationSystem.Repositories.DatTV.Models;

namespace BloodDonationSystem.Services.DatTV
{
    public class UserLocationsDatTVService : IUserLocationsDatTVService
    {
        private readonly IUnitOfWork _unitOfWork;
        public UserLocationsDatTVService() => _unitOfWork ??= new UnitOfWork();

        public async Task<int> CreateAsync(UserLocationsDatTv userLocationsDatTv)
        {
            return await _unitOfWork.UserLocationsDatTvRepository.CreateAsync(userLocationsDatTv);
        }

        public async Task<UserLocationsDatTv> DeleteByBloodSeekerId(int BloodSeekerId)
        {
            return await _unitOfWork.UserLocationsDatTvRepository.DeleteByBloodSeeker(BloodSeekerId);
        }

        public async Task<List<UserLocationsDatTv>> GetAllAsync()
        {
            
            return new List<UserLocationsDatTv>();
        }

        public async Task<UserLocationsDatTv> GetByBloodSeekerId(int id)
        {

            return await _unitOfWork.UserLocationsDatTvRepository.GetByBlooSeeker(id);
        }

    }
}

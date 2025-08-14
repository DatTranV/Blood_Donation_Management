using BloodDonationSystem.Repositories.DatTV.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BloodDonationSystem.Repositories.DatTV;

namespace BloodDonationSystem.Services.DatTV
{
    public class BloodGroupHienNHService : IBloodGroupHienNHService
    {
        private readonly IUnitOfWork _unitOfWork;
        public BloodGroupHienNHService() => _unitOfWork ??= new UnitOfWork();
        public async Task<List<BloodGroupHienNh>> GetAllAsync()
        {
            return await _unitOfWork.BloodGroupHienNhRepository.GetAllAsync();
        }
    }
}

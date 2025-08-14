using BloodDonationSystem.Repositories.DatTV.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodDonationSystem.Services.DatTV
{
    public interface IBloodSeekersDatTVService
    {
        Task<List<BloodSeekersDatTv>> GetAllAsync();
        Task<BloodSeekersDatTv> GetByIdAsync(int id);
        //Task<List<BloodSeekersDatTv>> SearchAsync(int id, decimal weight, int bloodgroup);
        //Task<int> CreateAsync(BloodSeekersDatTv bloodDonationRegistrationHienNH);
        //Task<int> UpdateAsync(BloodSeekersDatTv bloodDonationRegistrationHienNH);
        Task<bool> DeleteAsync(int id);
        Task<int> CreateAsync(BloodSeekersDatTv bloodSeekersDatTv);
        Task<int> UpdateAsync(BloodSeekersDatTv bloodSeekersDatTv);

        Task<List<BloodSeekersDatTv>> GetAllPaginatedAsync(int pageNumber, int pageSize);

        Task<(List<BloodSeekersDatTv> Results, int TotalCount)> SearchWithCountAsync(
     string? name,
    string? address,
    string? locationType,
    int? bloodGroupId,
    int pageNumber,
    int pageSize);
      
    }
}

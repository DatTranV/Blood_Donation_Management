using BloodDonationSystem.Repositories.DatTV.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodDonationSystem.Services.DatTV
{
    public interface IUserLocationsDatTVService
    {
        Task<List<UserLocationsDatTv>> GetAllAsync();
        Task<UserLocationsDatTv> GetByBloodSeekerId(int id);
        Task<UserLocationsDatTv> DeleteByBloodSeekerId(int id);

        Task<int> CreateAsync(UserLocationsDatTv userLocationsDatTv);

    }
}

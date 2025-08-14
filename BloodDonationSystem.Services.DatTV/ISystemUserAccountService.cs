using BloodDonationSystem.Repositories.DatTV.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodDonationSystem.Services.DatTV
{
    public interface ISystemUserAccountService
    {
        Task<List<SystemUserAccount>> GetAll();
        Task<SystemUserAccount> GetUserAccount(string username, string password);

    }
}

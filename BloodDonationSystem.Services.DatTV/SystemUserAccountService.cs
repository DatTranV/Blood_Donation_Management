using BloodDonationSystem.Repositories.DatTV.Models;
using BloodDonationSystem.Repositories.DatTV;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodDonationSystem.Services.DatTV
{
    public class SystemUserAccountService : ISystemUserAccountService
    {
        private readonly SystemUserAccountRepository _repository;

        public SystemUserAccountService() => _repository = new SystemUserAccountRepository();

        public async Task<List<SystemUserAccount>> GetAll()
        {
            return await _repository.GetAllAsync();
        }

        public async Task<SystemUserAccount> GetUserAccount(string username, string password)
        {
            return await _repository.GetUserAccount(username, password);
        }
    }
}

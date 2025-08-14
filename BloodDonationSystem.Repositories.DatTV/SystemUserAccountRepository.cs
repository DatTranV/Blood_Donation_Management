using BloodDonationSystem.Repositories.DatTV.Basic;
using BloodDonationSystem.Repositories.DatTV.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodDonationSystem.Repositories.DatTV
{
    public class SystemUserAccountRepository : GenericRepository<SystemUserAccount>
    {
        public SystemUserAccountRepository() { }
        public SystemUserAccountRepository(SU25_PRN222_SE1706_G3_BloodDonationSystemContext context) => _context = context;


    
        public async Task<SystemUserAccount> GetUserAccount(string userName, string password)
        {
            return await _context.SystemUserAccounts.FirstOrDefaultAsync(u => u.Email == userName && u.Password == password && u.IsActive == true);
        }
    }
}

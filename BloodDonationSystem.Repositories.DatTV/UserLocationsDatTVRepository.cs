using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BloodDonationSystem.Repositories.DatTV.Basic;
using BloodDonationSystem.Repositories.DatTV.Models;
using Microsoft.EntityFrameworkCore;

namespace BloodDonationSystem.Repositories.DatTV
{
    public class UserLocationsDatTVRepository : GenericRepository<UserLocationsDatTv>
    {
        public UserLocationsDatTVRepository()
        {
        }
        public UserLocationsDatTVRepository(SU25_PRN222_SE1706_G3_BloodDonationSystemContext context) => _context = context;
        public async Task<UserLocationsDatTv> GetByBlooSeeker(int id)
        {
            var userLocation = await _context.UserLocationsDatTvs.Include(d => d.BloodSeekersDatTv).FirstOrDefaultAsync(c => c.BloodSeekersDatTvid == id);
            return userLocation ?? new UserLocationsDatTv();
        }
        public async Task<UserLocationsDatTv?> DeleteByBloodSeeker(int id)
        {
            var userLocation = await _context.UserLocationsDatTvs
                .FirstOrDefaultAsync(u => u.BloodSeekersDatTvid == id);

            if (userLocation != null)
            {
                _context.UserLocationsDatTvs.Remove(userLocation);
                await _context.SaveChangesAsync();
            }

            return userLocation;
        }

    }
}

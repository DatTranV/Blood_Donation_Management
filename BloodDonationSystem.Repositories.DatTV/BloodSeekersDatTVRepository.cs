using BloodDonationSystem.Repositories.DatTV.Basic;
using BloodDonationSystem.Repositories.DatTV.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace BloodDonationSystem.Repositories.DatTV
{
   
        public class BloodSeekersDatTVRepository : GenericRepository<BloodSeekersDatTv>
        {
            

            public BloodSeekersDatTVRepository(SU25_PRN222_SE1706_G3_BloodDonationSystemContext context) => _context = context;

            public async Task<List<BloodSeekersDatTv>> GetAllAsync()
            {
                return await _context.BloodSeekersDatTvs.Include(p => p.BloodGroupHienNh).Include(p=>p.UserAccount).ToListAsync();
            }

            public async Task<BloodSeekersDatTv> GetByIdAsync(int id)
            {
                return await _context.BloodSeekersDatTvs.Include(d => d.BloodGroupHienNh).Include(p => p.UserAccount).Include(p => p.UserLocationsDatTv).FirstOrDefaultAsync(c => c.BloodSeekersDatTvid == id);
              
            }

        public async Task<List<BloodSeekersDatTv>> GetAllPaginatedAsync(int pageNumber, int pageSize)
        {
            return await _context.BloodSeekersDatTvs
                .Include(p => p.BloodGroupHienNh)
                .Include(p => p.UserAccount)
                .Include(p => p.UserLocationsDatTv)
                .OrderByDescending(p => p.BloodSeekersDatTvid)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }


        public async Task<(List<BloodSeekersDatTv> Results, int TotalCount)> SearchWithCountAsync(
    string? name,
    string? address,
    string? locationType,
    int? bloodGroupId,
    int pageNumber,
    int pageSize)
        {
            var query = _context.BloodSeekersDatTvs
                .Include(p => p.BloodGroupHienNh)
                .Include(p => p.UserAccount)
                .Include(p => p.UserLocationsDatTv)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(name))
                query = query.Where(p => p.UserAccount.FullName.Contains(name));
            if (!string.IsNullOrWhiteSpace(address))
                query = query.Where(p => p.UserLocationsDatTv.Address.Contains(address));
            if (!string.IsNullOrWhiteSpace(locationType))
                query = query.Where(p => p.UserLocationsDatTv.LocationType.Contains(locationType));

            if (bloodGroupId.HasValue)
                query = query.Where(p => p.BloodGroupHienNhid == bloodGroupId.Value);
           
            var totalCount = await query.CountAsync();

            var results = await query
                .OrderByDescending(p => p.BloodSeekersDatTvid)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return (results, totalCount);
        }

    }
    
}

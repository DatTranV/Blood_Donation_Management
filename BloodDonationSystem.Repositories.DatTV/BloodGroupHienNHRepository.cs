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
    public class BloodGroupHienNHRepository : GenericRepository<BloodGroupHienNh>
    {
        public BloodGroupHienNHRepository() { }

        public BloodGroupHienNHRepository(SU25_PRN222_SE1706_G3_BloodDonationSystemContext context) => _context = context;

    }
}

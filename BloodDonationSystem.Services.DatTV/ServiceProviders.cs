using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BloodDonationSystem.Services.DatTV
{
    public interface IServiceProviders
    {
        IBloodGroupHienNHService BloodGroupHienNhService { get; }
        IBloodSeekersDatTVService BloodSeekersDatTvService { get; }
        ISystemUserAccountService SystemUserAccountService { get; }
        IUserLocationsDatTVService UserLocationsDatTvService { get; }
    
    }
    public class ServiceProviders : IServiceProviders
    {
        private ISystemUserAccountService _systemUserAccountService;
        private IBloodGroupHienNHService _bloodGroupHienNhService;
        private IBloodSeekersDatTVService _bloodSeekersDatTvService;
        private IUserLocationsDatTVService _userLocationsDatTvService;

        public ServiceProviders()
        {         
        }
        public ISystemUserAccountService SystemUserAccountService
        {
            get { return _systemUserAccountService ??= new SystemUserAccountService(); }
        }
        public IBloodGroupHienNHService BloodGroupHienNhService
        {
            get { return _bloodGroupHienNhService ??= new BloodGroupHienNHService(); }
        }
        public IBloodSeekersDatTVService BloodSeekersDatTvService
        {
            get { return _bloodSeekersDatTvService ??= new BloodSeekersDatTVService(); }
        }
        public IUserLocationsDatTVService UserLocationsDatTvService
        {
            get { return _userLocationsDatTvService ??= new UserLocationsDatTVService(); }
        }

      
        public object? GetService(Type serviceType)
        {
            throw new NotImplementedException();
        }
    }
}

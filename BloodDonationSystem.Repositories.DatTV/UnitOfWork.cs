using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BloodDonationSystem.Repositories.DatTV.Models;

namespace BloodDonationSystem.Repositories.DatTV
{
    public interface IUnitOfWork : IDisposable
    {
        SystemUserAccountRepository SystemUserAccountRepository { get; }
        BloodGroupHienNHRepository BloodGroupHienNhRepository { get; }
        BloodSeekersDatTVRepository BloodSeekersDatTvRepository { get; }
        UserLocationsDatTVRepository UserLocationsDatTvRepository { get; }

        int SaveChangesWithTransaction();
        Task<int> SaveChangesWithTransactionAsync();
    }
    public class UnitOfWork : IUnitOfWork
    {
        private readonly SU25_PRN222_SE1706_G3_BloodDonationSystemContext _context;
        private SystemUserAccountRepository _systemUserAccountRepository;
        private BloodGroupHienNHRepository _bloodGroupHienNhRepository;
        private BloodSeekersDatTVRepository _bloodSeekersDatTvRepository;
        private UserLocationsDatTVRepository _userLocationsDatTvRepository;

        public UnitOfWork() => _context ??= new SU25_PRN222_SE1706_G3_BloodDonationSystemContext();

           
        public SystemUserAccountRepository SystemUserAccountRepository
        {
            get { return _systemUserAccountRepository ??= new SystemUserAccountRepository(_context); }
        }
        public BloodGroupHienNHRepository BloodGroupHienNhRepository
        {
            get { return _bloodGroupHienNhRepository ??= new BloodGroupHienNHRepository(_context); }
        }

        public BloodSeekersDatTVRepository BloodSeekersDatTvRepository
        {
            get { return _bloodSeekersDatTvRepository ??= new BloodSeekersDatTVRepository(_context); }
        }
        public UserLocationsDatTVRepository UserLocationsDatTvRepository
        {
            get { return _userLocationsDatTvRepository ??= new UserLocationsDatTVRepository(_context); }
        }

        public void Dispose()
        {
            throw new NotImplementedException();
        }

        public int SaveChangesWithTransaction()
        {
            int result = -1;

            //System.Data.IsolationLevel.Snapshot
            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    result = _context.SaveChanges();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    //Log Exception Handling message                      
                    result = -1;
                    dbContextTransaction.Rollback();
                }
            }

            return result;
        }

        public async Task<int> SaveChangesWithTransactionAsync()
        {
            int result = -1;

            //System.Data.IsolationLevel.Snapshot
            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    result = await _context.SaveChangesAsync();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    //Log Exception Handling message                      
                    result = -1;
                    dbContextTransaction.Rollback();
                }
            }

            return result;
        }
    }
}

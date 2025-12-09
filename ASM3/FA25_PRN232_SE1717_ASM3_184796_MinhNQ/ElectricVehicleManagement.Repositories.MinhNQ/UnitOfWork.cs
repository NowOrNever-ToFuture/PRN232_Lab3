using ElectricVehicleManagement.Repositories.MinhNQ.DBContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Repositories.MinhNQ
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext _context;
        private readonly DealersMinhNqRepository _dealersMinhNqRepository;
        private readonly DealerContractsMinhNqRepository _dealerContractsMinhNqRepository;
        private readonly SystemUserAccountRepository _systemUserAccountRepository;

        public UnitOfWork() => _context ??= new FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext();

        public DealersMinhNqRepository DealersMinhNqRepository
        {
            get
            {
                return _dealersMinhNqRepository ?? new DealersMinhNqRepository(_context);
            }
        }
        

        public DealerContractsMinhNqRepository DealerContractsMinhNqRepository
        {
            get
            {
                return _dealerContractsMinhNqRepository ?? new DealerContractsMinhNqRepository(_context);
            }
        }

        public SystemUserAccountRepository SystemUserAccountRepository
        {
            get
            {
                return _systemUserAccountRepository ?? new SystemUserAccountRepository(_context);
            }
        }


        public int SaveChangesWithTransaction()
        {
            int result = -1;

            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    result = _context.SaveChanges();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    result = -1;
                    dbContextTransaction.Rollback();
                }
            }

            return result;
        }

        public async Task<int> SaveChangesWithTransactionAsync()
        {
            int result = -1;

            using (var dbContextTransaction = _context.Database.BeginTransaction())
            {
                try
                {
                    result = await _context.SaveChangesAsync();
                    dbContextTransaction.Commit();
                }
                catch (Exception)
                {
                    result = -1;
                    dbContextTransaction.Rollback();
                }
            }

            return result;
        }
    }
}

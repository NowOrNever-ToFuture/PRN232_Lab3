using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Repositories.MinhNQ
{
    public interface IUnitOfWork
    {
        DealersMinhNqRepository DealersMinhNqRepository { get; }
        DealerContractsMinhNqRepository DealerContractsMinhNqRepository { get; }
        SystemUserAccountRepository SystemUserAccountRepository { get; }
        int SaveChangesWithTransaction();
        Task<int> SaveChangesWithTransactionAsync();
    }
}

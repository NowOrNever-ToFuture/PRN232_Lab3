using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Services.MinhNQ
{
    public interface IServiceProviders
    {
        IDealersMinhNqService dealersMinhNqService { get; }

        DealerContractsMinhNqService dealerContractsMinhNqService { get; }

        SystemUserAccountService systemUserAccountService { get; }
    }
}

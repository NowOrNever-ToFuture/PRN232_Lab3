using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Services.MinhNQ
{
    public class ServiceProviders : IServiceProviders
    {
        DealerContractsMinhNqService _dealerContractsMinhNqService;
        IDealersMinhNqService _dealersMinhNqService;
        SystemUserAccountService _systemUserAccountService;

        public ServiceProviders()
        {

        }
        public IDealersMinhNqService dealersMinhNqService
        {
            get { return _dealersMinhNqService ??= new DealersMinhNqService(); }
        }
       
        public DealerContractsMinhNqService dealerContractsMinhNqService
        {
            get { return _dealerContractsMinhNqService ??= new DealerContractsMinhNqService(); }
        }

        public SystemUserAccountService systemUserAccountService
        {
            get { return _systemUserAccountService ??= new SystemUserAccountService(); }
        }
    }
}

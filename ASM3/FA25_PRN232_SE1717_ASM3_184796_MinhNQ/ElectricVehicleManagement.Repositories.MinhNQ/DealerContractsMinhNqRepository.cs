using ElectricVehicleManagement.Repositories.MinhNQ.Basic;
using ElectricVehicleManagement.Repositories.MinhNQ.DBContext;
using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Repositories.MinhNQ
{
    public class DealerContractsMinhNqRepository : GenericRepository<DealerContractsMinhNq>
    {
        public DealerContractsMinhNqRepository() => _context ??= new DBContext.FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext();
        public DealerContractsMinhNqRepository(FA25_PRN232_SE1717_G1_ElectricVehicleManagementContext context) => _context = context;
    }
}

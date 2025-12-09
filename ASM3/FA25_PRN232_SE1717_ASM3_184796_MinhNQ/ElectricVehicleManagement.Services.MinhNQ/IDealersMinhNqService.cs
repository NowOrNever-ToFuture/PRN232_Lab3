using ElectricVehicleManagement.Repositories.MinhNQ.ModelExtensions;
using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Services.MinhNQ
{
    public interface IDealersMinhNqService
    {
        Task<List<DealersMinhNq>> GetAllAsync();
        Task<DealersMinhNq> GetByIdAsync(int id);
        Task<List<DealersMinhNq>> SearchAsync(string DealerName, string PhoneNumber, DateTime? ContractDate);
        Task<PaginationResult<List<DealersMinhNq>>> SearchWithPagingAsync(DealersMinhNqSearchRequest searchRequest);
        Task<int> CreateAsync(DealersMinhNq dealerMinhNq);
        Task<int> UpdateAsync(DealersMinhNq dealerMinhNq);
        Task<bool> DeleteAsync(int id);


    }
}

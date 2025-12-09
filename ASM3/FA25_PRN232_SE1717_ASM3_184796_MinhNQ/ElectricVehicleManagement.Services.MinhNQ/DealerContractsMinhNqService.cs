using ElectricVehicleManagement.Repositories.MinhNQ;
using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Services.MinhNQ
{
    public class DealerContractsMinhNqService
    {
        //private readonly DealerContractsMinhNqRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        //public DealerContractsMinhNqService() => _repository = new DealerContractsMinhNqRepository();
        public DealerContractsMinhNqService()
        {
            _unitOfWork = new UnitOfWork();
        }

        public async Task<List<DealerContractsMinhNq>> GetAllAsync()
        {
            try
            {
                return await _unitOfWork.DealerContractsMinhNqRepository.GetAllAsync();
            }
            catch (Exception ex) { }

            return new List<DealerContractsMinhNq>();
        }
    }
}

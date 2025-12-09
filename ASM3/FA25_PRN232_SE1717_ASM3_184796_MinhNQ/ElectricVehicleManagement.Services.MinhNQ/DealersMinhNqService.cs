using ElectricVehicleManagement.Repositories.MinhNQ;
using ElectricVehicleManagement.Repositories.MinhNQ.ModelExtensions;
using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Services.MinhNQ
{
    public class DealersMinhNqService : IDealersMinhNqService
    {
        //private readonly DealersMinhNqRepository _repository;
        private readonly IUnitOfWork _unitOfWork;

        //public DealersMinhNqService() => _repository = new DealersMinhNqRepository();
        public DealersMinhNqService()
        {
            _unitOfWork = new UnitOfWork();
        }
        public async Task<int> CreateAsync(DealersMinhNq dealerMinhNq)
        {
            return await _unitOfWork.DealersMinhNqRepository.CreateAsync(dealerMinhNq);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var a = await _unitOfWork.DealersMinhNqRepository.GetByIdAsync(id);
            if (a == null)

                return false;

            await _unitOfWork.DealersMinhNqRepository.RemoveAsync(a);
            return true;
        }

        public Task<List<DealersMinhNq>> GetAllAsync()
        {
            return _unitOfWork.DealersMinhNqRepository.GetAllAsync();
        }

        public async Task<DealersMinhNq> GetByIdAsync(int id)
        {
            return await _unitOfWork.DealersMinhNqRepository.GetByIdAsync(id);
        }

        public async Task<List<DealersMinhNq>> SearchAsync(string DealerName, string PhoneNumber, DateTime? ContractDate)
        {
            return await _unitOfWork.DealersMinhNqRepository.SearchAsync(DealerName, PhoneNumber, ContractDate);
        }

        public async Task<PaginationResult<List<DealersMinhNq>>> SearchWithPagingAsync(DealersMinhNqSearchRequest searchRequest)
        {
            return await _unitOfWork.DealersMinhNqRepository.SearchWithPagingAsync(searchRequest);
        }

        public Task<int> UpdateAsync(DealersMinhNq dealerMinhNq)
        {
            return _unitOfWork.DealersMinhNqRepository.UpdateAsync(dealerMinhNq);
        }
    }
}

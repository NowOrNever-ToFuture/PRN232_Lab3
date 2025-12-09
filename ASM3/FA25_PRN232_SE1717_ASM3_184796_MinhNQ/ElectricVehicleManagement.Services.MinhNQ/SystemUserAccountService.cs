using ElectricVehicleManagement.Repositories.MinhNQ;
using ElectricVehicleManagement.Repositories.MinhNQ.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ElectricVehicleManagement.Services.MinhNQ
{
    public class SystemUserAccountService
    {
        //private readonly SystemUserAccountRepository _repository;
        private readonly IUnitOfWork _unitOfWork;
        //public SystemUserAccountService() => _repository = new SystemUserAccountRepository();
        public SystemUserAccountService()
        {
            _unitOfWork = new UnitOfWork();
        }

        public async Task<SystemUserAccount> GetUserAccount(string username, string password)
        {
            try
            {
                return await _unitOfWork.SystemUserAccountRepository.GetUserAccountAsync(username, password);
            }
            catch (Exception ex)
            {


            }
            return null;

        }
    }
}

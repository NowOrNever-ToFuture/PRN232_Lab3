using ElectricVehicleManagement.Services.MinhNQ;
using Microsoft.AspNetCore.Mvc;

namespace ElectricVehicleM.GrpcService.MinhNQ.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DealerContractsController : ControllerBase
    {
        private readonly IServiceProviders _serviceProviders;

        public DealerContractsController(IServiceProviders serviceProviders)
        {
            _serviceProviders = serviceProviders;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            try
            {
                var contracts = await _serviceProviders.dealerContractsMinhNqService.GetAllAsync();
                var result = contracts.Select(c => new
                {
                    ContractMinhNqid = c.ContractMinhNqid,
                    DisplayName = $"{c.ContractDate?.ToString("dd/MM/yyyy")} - Contract #{c.ContractMinhNqid}"
                }).ToList();
                return Ok(result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
        }
    }
}

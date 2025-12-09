using ElectricVehicleM.GrpcService.MinhNQ.Protos;
using ElectricVehicleManagement.Services.MinhNQ;
using Grpc.Core;

namespace ElectricVehicleM.GrpcService.MinhNQ.Services
{
    public class DealersMinhNqGRPCService : DealersMinhNqGRPC.DealersMinhNqGRPCBase
    {
        private readonly IServiceProviders _serviceProviders;

        public DealersMinhNqGRPCService()
        {
            _serviceProviders = new ServiceProviders();
        }

        public override async Task<DealerMinhNqList> GetAllAsync(EmptyRequest request, ServerCallContext context)
        {
            var dealers = await _serviceProviders.dealersMinhNqService.GetAllAsync();
            var response = new DealerMinhNqList();

            foreach (var dealer in dealers)
            {
                response.Items.Add(MapToDealerMinhNq(dealer));
            }

            return response;
        }

        public override async Task<DealerMinhNq> GetByIdAsync(DealerMinhNqIdRequest request, ServerCallContext context)
        {
            var dealer = await _serviceProviders.dealersMinhNqService.GetByIdAsync(request.DealerMinhNqid);
            return MapToDealerMinhNq(dealer);
        }

        public override async Task<MutationRelay> CreateAsync(DealerMinhNq request, ServerCallContext context)
        {
            try
            {
                var dealer = MapToDealersMinhNqModel(request);
                
                // Debug: Log the ID value
                Console.WriteLine($"[DEBUG] Creating dealer with ID: {dealer.DealerMinhNqid}, Name: {dealer.DealerName}");
                
                var result = await _serviceProviders.dealersMinhNqService.CreateAsync(dealer);
                return new MutationRelay { Result = result };
            }
            catch (Exception ex)
            {
                throw new RpcException(new Status(StatusCode.Internal, $"Error creating dealer: {ex.Message} | InnerException: {ex.InnerException?.Message}"));
            }
        }

        public override async Task<MutationRelay> UpdateAsync(DealerMinhNq request, ServerCallContext context)
        {
            var dealer = MapToDealersMinhNqModel(request);
            var result = await _serviceProviders.dealersMinhNqService.UpdateAsync(dealer);
            return new MutationRelay { Result = result };
        }

        public override async Task<MutationRelay> DeleteAsync(DealerMinhNqIdRequest request, ServerCallContext context)
        {
            var result = await _serviceProviders.dealersMinhNqService.DeleteAsync(request.DealerMinhNqid);
            return new MutationRelay { Result = result ? 1 : 0 };
        }

        private DealerMinhNq MapToDealerMinhNq(ElectricVehicleManagement.Repositories.MinhNQ.Models.DealersMinhNq dealer)
        {
            var dealerProto = new DealerMinhNq
            {
                DealerMinhNqid = dealer.DealerMinhNqid,
                DealerName = dealer.DealerName ?? string.Empty,
                Location = dealer.Location ?? string.Empty,
                ContactPerson = dealer.ContactPerson ?? string.Empty,
                PhoneNumber = dealer.PhoneNumber ?? string.Empty,
                ContractDate = dealer.ContractDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                CreatedAt = dealer.CreatedAt?.ToString("yyyy-MM-dd HH:mm:ss") ?? string.Empty
            };

            if (dealer.IsActive.HasValue)
                dealerProto.IsActive = dealer.IsActive.Value;
            
            if (dealer.SalesTarget.HasValue)
                dealerProto.SalesTarget = (double)dealer.SalesTarget.Value;
            
            if (dealer.DebtAmount.HasValue)
                dealerProto.DebtAmount = (double)dealer.DebtAmount.Value;
            
            if (dealer.ContractMinhNqid.HasValue)
                dealerProto.ContractMinhNqid = dealer.ContractMinhNqid.Value;

            if (dealer.ContractMinhNq != null)
            {
                dealerProto.ContractMinhNq = new DealerContractMinhNq
                {
                    ContractMinhNqid = dealer.ContractMinhNq.ContractMinhNqid,
                    ContractDate = dealer.ContractMinhNq.ContractDate?.ToString("yyyy-MM-dd") ?? string.Empty,
                    ExpiryDate = dealer.ContractMinhNq.ExpiryDate?.ToString("yyyy-MM-dd") ?? string.Empty
                };

                if (dealer.ContractMinhNq.IsSigned.HasValue)
                    dealerProto.ContractMinhNq.IsSigned = dealer.ContractMinhNq.IsSigned.Value;
            }

            return dealerProto;
        }

        private ElectricVehicleManagement.Repositories.MinhNQ.Models.DealersMinhNq MapToDealersMinhNqModel(DealerMinhNq dealerProto)
        {
            var dealer = new ElectricVehicleManagement.Repositories.MinhNQ.Models.DealersMinhNq
            {
                DealerName = dealerProto.DealerName,
                Location = dealerProto.Location,
                ContactPerson = dealerProto.ContactPerson,
                PhoneNumber = dealerProto.PhoneNumber
            };

            // Set ID for Update operations (when ID > 0)
            if (dealerProto.DealerMinhNqid > 0)
            {
                dealer.DealerMinhNqid = dealerProto.DealerMinhNqid;
            }
            // For Create operations, ID will be auto-generated by repository

            if (!string.IsNullOrEmpty(dealerProto.ContractDate))
                dealer.ContractDate = DateTime.Parse(dealerProto.ContractDate);

            if (dealerProto.IsActive != null)
                dealer.IsActive = dealerProto.IsActive;
            else
                dealer.IsActive = true; // Default to true if not specified

            if (dealerProto.SalesTarget != null && dealerProto.SalesTarget > 0)
                dealer.SalesTarget = (decimal)dealerProto.SalesTarget;

            if (dealerProto.DebtAmount != null && dealerProto.DebtAmount > 0)
                dealer.DebtAmount = (decimal)dealerProto.DebtAmount;

            // Set CreatedAt
            if (!string.IsNullOrEmpty(dealerProto.CreatedAt) && dealerProto.DealerMinhNqid > 0)
                dealer.CreatedAt = DateTime.Parse(dealerProto.CreatedAt);
            else
                dealer.CreatedAt = DateTime.Now; // Always set current time

            // Only set ContractMinhNqid if it has a valid value (not 0)
            if (dealerProto.ContractMinhNqid != null && dealerProto.ContractMinhNqid > 0)
                dealer.ContractMinhNqid = dealerProto.ContractMinhNqid;
            else
                dealer.ContractMinhNqid = null;

            return dealer;
        }
    }
}

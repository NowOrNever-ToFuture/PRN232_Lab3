using ElectricVehicleM.GrpcService.MinhNQ.Protos;
using Grpc.Net.Client;

namespace ElectricVehicleM.MVCWebApp.MinhNQ.Service
{
    public class DealersMinhNqGrpcClient
    {
        private readonly GrpcChannel _channel;
        private readonly DealersMinhNqGRPC.DealersMinhNqGRPCClient _client;

        public DealersMinhNqGrpcClient(IConfiguration configuration)
        {
            var grpcAddress = configuration["GrpcSettings:ServerUrl"] ?? "https://localhost:7175";
            _channel = GrpcChannel.ForAddress(grpcAddress);
            _client = new DealersMinhNqGRPC.DealersMinhNqGRPCClient(_channel);
        }

        public async Task<List<DealerMinhNq>> GetAllAsync()
        {
            try
            {
                var request = new EmptyRequest();
                var response = await _client.GetAllAsyncAsync(request);
                return response.Items.ToList();
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calling gRPC service: {ex.Message}", ex);
            }
        }

        public async Task<DealerMinhNq> GetByIdAsync(int id)
        {
            try
            {
                var request = new DealerMinhNqIdRequest { DealerMinhNqid = id };
                return await _client.GetByIdAsyncAsync(request);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calling gRPC service: {ex.Message}", ex);
            }
        }

        public async Task<int> CreateAsync(DealerMinhNq dealer)
        {
            try
            {
                var response = await _client.CreateAsyncAsync(dealer);
                return response.Result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calling gRPC service: {ex.Message}", ex);
            }
        }

        public async Task<int> UpdateAsync(DealerMinhNq dealer)
        {
            try
            {
                var response = await _client.UpdateAsyncAsync(dealer);
                return response.Result;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calling gRPC service: {ex.Message}", ex);
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            try
            {
                var request = new DealerMinhNqIdRequest { DealerMinhNqid = id };
                var response = await _client.DeleteAsyncAsync(request);
                return response.Result == 1;
            }
            catch (Exception ex)
            {
                throw new Exception($"Error calling gRPC service: {ex.Message}", ex);
            }
        }
    }
}

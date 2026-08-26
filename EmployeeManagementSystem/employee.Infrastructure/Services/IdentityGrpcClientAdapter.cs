using Employee.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Employee.Infrastructure.Services;

public class IdentityGrpcClientAdapter : IIdentityGrpcService
{
    private readonly Identity.API.IdentityGrpc.IdentityGrpcClient _client;
    private readonly ILogger<IdentityGrpcClientAdapter> _logger;

    public IdentityGrpcClientAdapter(Identity.API.IdentityGrpc.IdentityGrpcClient client, ILogger<IdentityGrpcClientAdapter> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<(bool Exists, string FullName)> CheckUserExistsAsync(Guid userId)
    {
        try
        {
            var request = new Identity.API.UserRequest { UserId = userId.ToString() };
            var response = await _client.CheckUserExistsAsync(request);
            return (response.Exists, response.FullName);
        }
        catch (Grpc.Core.RpcException ex)
        {
            _logger.LogError(ex, "gRPC call to Identity Service failed for UserId: {UserId}", userId);
            throw new InvalidOperationException("سرویس هویتی gRPC در دسترس نیست.", ex);
        }
    }
}

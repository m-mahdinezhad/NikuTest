using Grpc.Core;
using Identity.Application.Services;

namespace Identity.API.Services;

public class IdentityGrpcServiceImpl : IdentityGrpc.IdentityGrpcBase
{
    private readonly UserService _userService;
    private readonly ILogger<IdentityGrpcServiceImpl> _logger;

    public IdentityGrpcServiceImpl(UserService userService, ILogger<IdentityGrpcServiceImpl> logger)
    {
        _userService = userService;
        _logger = logger;
    }

    public override async Task<UserResponse> CheckUserExists(UserRequest request, ServerCallContext context)
    {
        _logger.LogInformation("gRPC Request: Checking user {UserId}", request.UserId);

        if (!Guid.TryParse(request.UserId, out var guidId))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "شناسه نامعتبر است."));

        var result = await _userService.GetByIdAsync(guidId);

        return new UserResponse
        {
            Exists = result.Data != null,
            FullName = result.Data?.FullName ?? ""
        };
    }
}

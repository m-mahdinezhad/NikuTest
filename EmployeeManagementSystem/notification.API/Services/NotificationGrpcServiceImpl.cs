using Grpc.Core;
using Notification.Application.DTOs;
using Notification.Application.Services;

namespace Notification.API.Services;

public class NotificationGrpcServiceImpl : NotificationGrpc.NotificationGrpcBase
{
    private readonly NotificationService _notificationService;
    private readonly ILogger<NotificationGrpcServiceImpl> _logger;

    public NotificationGrpcServiceImpl(NotificationService notificationService, ILogger<NotificationGrpcServiceImpl> logger)
    {
        _notificationService = notificationService;
        _logger = logger;
    }

    public override async Task<NotificationResponse> SendNotification(SendNotificationRequest request, ServerCallContext context)
    {
        _logger.LogInformation("gRPC Request: Notification for UserId: {UserId}", request.UserId);

        if (!Guid.TryParse(request.UserId, out var userId))
            throw new RpcException(new Status(StatusCode.InvalidArgument, "شناسه کاربر نامعتبر است."));

        var dto = new CreateNotificationDto(userId, request.Title, request.Message);
        await _notificationService.CreateAsync(dto);

        return new NotificationResponse { Success = true };
    }
}

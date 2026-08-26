using Employee.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace Employee.Infrastructure.Services;

public class NotificationGrpcClientAdapter : INotificationGrpcService
{
    private readonly Notification.API.NotificationGrpc.NotificationGrpcClient _client;
    private readonly ILogger<NotificationGrpcClientAdapter> _logger;

    public NotificationGrpcClientAdapter(Notification.API.NotificationGrpc.NotificationGrpcClient client, ILogger<NotificationGrpcClientAdapter> logger)
    {
        _client = client;
        _logger = logger;
    }

    public async Task<bool> SendNotificationAsync(Guid userId, string title, string message)
    {
        try
        {
            var request = new Notification.API.SendNotificationRequest
            {
                UserId = userId.ToString(),
                Title = title,
                Message = message
            };

            var response = await _client.SendNotificationAsync(request);
            return response.Success;
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to send notification for UserId: {UserId}", userId);
            return false;
        }
    }
}

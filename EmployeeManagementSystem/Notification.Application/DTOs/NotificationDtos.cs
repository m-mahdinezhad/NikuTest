namespace Notification.Application.DTOs;

public record CreateNotificationDto(Guid UserId, string Title, string Message);

public class NotificationResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }

    public static NotificationResponseDto FromDomain(Notification.Domain.Models.NotificationLog log) => new()
    {
        Id = log.Id,
        UserId = log.UserId,
        Title = log.Title,
        Message = log.Message,
        CreatedAt = log.CreatedAt
    };
}

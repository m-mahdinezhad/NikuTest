namespace Notification.Domain.Models;

public class NotificationLog
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Title { get; private set; } = null!;
    public string Message { get; private set; } = null!;
    public DateTime CreatedAt { get; private set; }

    private NotificationLog() { }

    public NotificationLog(Guid id, Guid userId, string title, string message)
    {
        Id = id;
        UserId = userId;
        Title = title ?? throw new ArgumentNullException(nameof(title));
        Message = message ?? throw new ArgumentNullException(nameof(message));
        CreatedAt = DateTime.UtcNow;
    }
}

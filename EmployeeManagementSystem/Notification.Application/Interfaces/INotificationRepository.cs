using Notification.Domain.Models;

namespace Notification.Application.Interfaces;

public interface INotificationRepository
{
    Task<NotificationLog?> GetByIdAsync(Guid id);
    Task<NotificationLog> AddAsync(NotificationLog notification);
    Task<IReadOnlyList<NotificationLog>> GetAllAsync(int page, int pageSize, Guid? userId = null);
    Task<int> GetCountAsync(Guid? userId = null);
}

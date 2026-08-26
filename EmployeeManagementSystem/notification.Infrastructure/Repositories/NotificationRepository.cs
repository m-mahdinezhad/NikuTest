using Notification.Application.Interfaces;
using Notification.Domain.Models;
using Notification.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Notification.Infrastructure.Repositories;

public class NotificationRepository : INotificationRepository
{
    private readonly NotificationDbContext _context;

    public NotificationRepository(NotificationDbContext context)
    {
        _context = context;
    }

    public async Task<NotificationLog?> GetByIdAsync(Guid id)
    {
        return await _context.NotificationLogs.FindAsync(id);
    }

    public async Task<NotificationLog> AddAsync(NotificationLog notification)
    {
        _context.NotificationLogs.Add(notification);
        await _context.SaveChangesAsync();
        return notification;
    }

    public async Task<IReadOnlyList<NotificationLog>> GetAllAsync(int page, int pageSize, Guid? userId = null)
    {
        var query = _context.NotificationLogs.AsQueryable();

        if (userId.HasValue)
            query = query.Where(n => n.UserId == userId.Value);

        return await query
            .OrderByDescending(n => n.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetCountAsync(Guid? userId = null)
    {
        var query = _context.NotificationLogs.AsQueryable();

        if (userId.HasValue)
            query = query.Where(n => n.UserId == userId.Value);

        return await query.CountAsync();
    }
}

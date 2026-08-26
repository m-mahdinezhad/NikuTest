using Microsoft.Extensions.Logging;
using Notification.Application.DTOs;
using Notification.Application.Interfaces;
using Notification.Domain.Models;

namespace Notification.Application.Services;

public class NotificationService
{
    private readonly INotificationRepository _notificationRepository;
    private readonly ILogger<NotificationService> _logger;

    public NotificationService(INotificationRepository notificationRepository, ILogger<NotificationService> logger)
    {
        _notificationRepository = notificationRepository;
        _logger = logger;
    }

    public async Task<NotificationResponseDto> CreateAsync(CreateNotificationDto dto)
    {
        _logger.LogInformation("Creating notification for UserId: {UserId}, Title: {Title}", dto.UserId, dto.Title);

        var notification = new NotificationLog(Guid.NewGuid(), dto.UserId, dto.Title, dto.Message);
        await _notificationRepository.AddAsync(notification);

        _logger.LogInformation("Notification created with Id: {Id}", notification.Id);
        return NotificationResponseDto.FromDomain(notification);
    }

    public async Task<NotificationResponseDto?> GetByIdAsync(Guid id)
    {
        var notification = await _notificationRepository.GetByIdAsync(id);
        return notification == null ? null : NotificationResponseDto.FromDomain(notification);
    }

    public async Task<List<NotificationResponseDto>> GetAllAsync(int page = 1, int pageSize = 10, Guid? userId = null)
    {
        var notifications = await _notificationRepository.GetAllAsync(page, pageSize, userId);
        return notifications.Select(NotificationResponseDto.FromDomain).ToList();
    }

    public async Task<int> GetCountAsync(Guid? userId = null)
    {
        return await _notificationRepository.GetCountAsync(userId);
    }
}

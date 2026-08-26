namespace Employee.Application.Interfaces;

public interface INotificationGrpcService
{
    Task<bool> SendNotificationAsync(Guid userId, string title, string message);
}

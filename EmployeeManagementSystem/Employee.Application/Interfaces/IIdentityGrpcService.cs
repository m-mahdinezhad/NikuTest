namespace Employee.Application.Interfaces;

public interface IIdentityGrpcService
{
    Task<(bool Exists, string FullName)> CheckUserExistsAsync(Guid userId);
}

using Identity.Domain.Models;

namespace Identity.Application.Interfaces;

public interface IUserRepository
{
    Task<User?> GetByIdAsync(Guid id);
    Task<User> AddAsync(User user);
    Task<IReadOnlyList<User>> GetAllAsync(int page, int pageSize, string? search = null);
    Task<int> GetCountAsync(string? search = null);
    Task<bool> ExistsByMobileAsync(string mobile, Guid? excludeId = null);
}

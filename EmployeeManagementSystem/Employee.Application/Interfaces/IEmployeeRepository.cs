namespace Employee.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<global::Employee.Domain.Models.Employee?> GetByIdAsync(Guid id);
    Task<global::Employee.Domain.Models.Employee> AddAsync(global::Employee.Domain.Models.Employee employee);
    Task UpdateAsync(global::Employee.Domain.Models.Employee employee);
    Task<IReadOnlyList<global::Employee.Domain.Models.Employee>> GetAllAsync(int page, int pageSize, string? department = null, string? search = null);
    Task<int> GetCountAsync(string? department = null, string? search = null);
    Task<bool> ExistsByUserIdAsync(Guid userId);
}

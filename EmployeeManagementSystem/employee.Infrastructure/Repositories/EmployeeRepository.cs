using Employee.Application.Interfaces;
using Employee.Domain.Models;
using Employee.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Employee.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly EmployeeDbContext _context;

    public EmployeeRepository(EmployeeDbContext context)
    {
        _context = context;
    }

    public async Task<Employee.Domain.Models.Employee?> GetByIdAsync(Guid id)
    {
        return await _context.Employees.FindAsync(id);
    }

    public async Task<Employee.Domain.Models.Employee> AddAsync(Employee.Domain.Models.Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task UpdateAsync(Employee.Domain.Models.Employee employee)
    {
        _context.Employees.Update(employee);
        await _context.SaveChangesAsync();
    }

    public async Task<IReadOnlyList<Employee.Domain.Models.Employee>> GetAllAsync(int page, int pageSize, string? department = null, string? search = null)
    {
        var query = _context.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(department))
            query = query.Where(e => e.Department == department);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => e.Position.Contains(search) || e.Department.Contains(search));

        return await query
            .OrderBy(e => e.Department)
            .ThenBy(e => e.Position)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<int> GetCountAsync(string? department = null, string? search = null)
    {
        var query = _context.Employees.AsQueryable();

        if (!string.IsNullOrWhiteSpace(department))
            query = query.Where(e => e.Department == department);

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(e => e.Position.Contains(search) || e.Department.Contains(search));

        return await query.CountAsync();
    }

    public async Task<bool> ExistsByUserIdAsync(Guid userId)
    {
        return await _context.Employees.AnyAsync(e => e.UserId == userId);
    }
}

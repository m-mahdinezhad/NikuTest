using Employee.Application.DTOs;
using Employee.Application.Interfaces;
using Employee.Domain.Models;
using Microsoft.Extensions.Logging;

namespace Employee.Application.Services;

public class EmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IIdentityGrpcService _identityGrpcService;
    private readonly INotificationGrpcService _notificationGrpcService;
    private readonly ILogger<EmployeeService> _logger;

    public EmployeeService(
        IEmployeeRepository employeeRepository,
        IIdentityGrpcService identityGrpcService,
        INotificationGrpcService notificationGrpcService,
        ILogger<EmployeeService> logger)
    {
        _employeeRepository = employeeRepository;
        _identityGrpcService = identityGrpcService;
        _notificationGrpcService = notificationGrpcService;
        _logger = logger;
    }

    public async Task<EmployeeResponseDto?> CreateAsync(CreateEmployeeDto dto)
    {
        _logger.LogInformation("Creating employee for UserId: {UserId}", dto.UserId);

        var (exists, fullName) = await _identityGrpcService.CheckUserExistsAsync(dto.UserId);
        if (!exists)
        {
            _logger.LogWarning("User {UserId} not found in Identity Service", dto.UserId);
            throw new InvalidOperationException("کاربر مورد نظر در سیستم هویت یافت نشد. عملیات لغو گردید.");
        }

        var preferences = new EmployeePreferences
        {
            Language = dto.Language,
            Theme = dto.Theme,
            ReceiveEmail = dto.ReceiveEmail,
            ReceiveSms = dto.ReceiveSms
        };

        var employee = new Employee.Domain.Models.Employee(
            Guid.NewGuid(), dto.UserId, dto.Department, dto.Position, dto.EmploymentDate, preferences);

        await _employeeRepository.AddAsync(employee);
        _logger.LogInformation("Employee created with Id: {Id}", employee.Id);

        _ = Task.Run(async () =>
        {
            try
            {
                await _notificationGrpcService.SendNotificationAsync(
                    dto.UserId, "ثبت‌نام کارمند",
                    $"کارمند {fullName} با موفقیت در دپارتمان {dto.Department} ثبت شد.");
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Failed to send notification for employee {EmployeeId}. Transaction not rolled back.", employee.Id);
            }
        });

        return EmployeeResponseDto.FromDomain(employee);
    }

    public async Task<EmployeeResponseDto?> GetByIdAsync(Guid id)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        return employee == null ? null : EmployeeResponseDto.FromDomain(employee);
    }

    public async Task<List<EmployeeResponseDto>> GetAllAsync(int page = 1, int pageSize = 10, string? department = null, string? search = null)
    {
        var employees = await _employeeRepository.GetAllAsync(page, pageSize, department, search);
        return employees.Select(EmployeeResponseDto.FromDomain).ToList();
    }

    public async Task<int> GetCountAsync(string? department = null, string? search = null)
    {
        return await _employeeRepository.GetCountAsync(department, search);
    }

    public async Task<EmployeeResponseDto?> UpdateAsync(Guid id, UpdateEmployeeDto dto)
    {
        _logger.LogInformation("Updating employee {Id}", id);
        var existing = await _employeeRepository.GetByIdAsync(id);
        if (existing == null) return null;

        var employee = new Employee.Domain.Models.Employee(
            existing.Id, existing.UserId, dto.Department, dto.Position, dto.EmploymentDate, existing.Preferences);

        await _employeeRepository.UpdateAsync(employee);
        return EmployeeResponseDto.FromDomain(employee);
    }

    public async Task<EmployeeResponseDto?> UpdatePreferencesAsync(Guid id, UpdatePreferencesDto dto)
    {
        _logger.LogInformation("Updating preferences for employee {Id}", id);
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null) return null;

        employee.UpdatePreferences(new EmployeePreferences
        {
            Language = dto.Language, Theme = dto.Theme,
            ReceiveEmail = dto.ReceiveEmail, ReceiveSms = dto.ReceiveSms
        });

        await _employeeRepository.UpdateAsync(employee);
        return EmployeeResponseDto.FromDomain(employee);
    }
}

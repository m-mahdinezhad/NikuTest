namespace Employee.Application.DTOs;

public record CreateEmployeeDto(
    Guid UserId,
    string Department,
    string Position,
    DateTime EmploymentDate,
    string Language,
    string Theme,
    bool ReceiveEmail,
    bool ReceiveSms);

public record UpdateEmployeeDto(
    string Department,
    string Position,
    DateTime EmploymentDate);

public record UpdatePreferencesDto(
    string Language,
    string Theme,
    bool ReceiveEmail,
    bool ReceiveSms);

public class EmployeeResponseDto
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string Department { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public DateTime EmploymentDate { get; set; }
    public EmployeePreferencesDto? Preferences { get; set; }

    public static EmployeeResponseDto FromDomain(Employee.Domain.Models.Employee employee) => new()
    {
        Id = employee.Id,
        UserId = employee.UserId,
        Department = employee.Department,
        Position = employee.Position,
        EmploymentDate = employee.EmploymentDate,
        Preferences = employee.Preferences != null ? new EmployeePreferencesDto
        {
            Language = employee.Preferences.Language,
            Theme = employee.Preferences.Theme,
            ReceiveEmail = employee.Preferences.ReceiveEmail,
            ReceiveSms = employee.Preferences.ReceiveSms
        } : null
    };
}

public class EmployeePreferencesDto
{
    public string Language { get; set; } = "fa";
    public string Theme { get; set; } = "dark";
    public bool ReceiveEmail { get; set; } = true;
    public bool ReceiveSms { get; set; } = false;
}

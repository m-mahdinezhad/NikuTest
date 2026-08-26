namespace Employee.Domain.Models;

public class EmployeePreferences
{
    public string Language { get; set; } = "fa";
    public string Theme { get; set; } = "dark";
    public bool ReceiveEmail { get; set; } = true;
    public bool ReceiveSms { get; set; } = false;
}

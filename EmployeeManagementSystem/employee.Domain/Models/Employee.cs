namespace Employee.Domain.Models;

public class Employee
{
    public Guid Id { get; private set; }
    public Guid UserId { get; private set; }
    public string Department { get; private set; } = null!;
    public string Position { get; private set; } = null!;
    public DateTime EmploymentDate { get; private set; }
    public EmployeePreferences Preferences { get; private set; } = null!;

    private Employee() { }

    public Employee(Guid id, Guid userId, string department, string position, DateTime employmentDate, EmployeePreferences preferences)
    {
        Id = id;
        UserId = userId;
        Department = department ?? throw new ArgumentNullException(nameof(department));
        Position = position ?? throw new ArgumentNullException(nameof(position));
        EmploymentDate = employmentDate;
        Preferences = preferences ?? new EmployeePreferences();
    }

    public void UpdatePreferences(EmployeePreferences newPreferences)
    {
        Preferences = newPreferences ?? throw new ArgumentNullException(nameof(newPreferences));
    }
}

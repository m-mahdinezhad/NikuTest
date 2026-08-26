namespace Identity.Application.DTOs;

public record CreateUserDto(string FullName, string Mobile);

public class UserResponseDto
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Mobile { get; set; } = string.Empty;
    public bool IsActive { get; set; }

    public static UserResponseDto FromDomain(Identity.Domain.Models.User user) => new()
    {
        Id = user.Id,
        FullName = user.FullName,
        Mobile = user.Mobile,
        IsActive = user.IsActive
    };
}

namespace OnboardingSystem.Application.DTOs.Users;

public class UpdateUserDto
{
    public string Email { get; set; } = string.Empty;
    public string? Password { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public bool IsActive { get; set; }
    public int? RoleId { get; set; }
    public int? UpdatedBy { get; set; }
}


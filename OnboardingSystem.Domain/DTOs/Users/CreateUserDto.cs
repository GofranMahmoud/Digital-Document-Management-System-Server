namespace OnboardingSystem.Application.DTOs.Users;

public class CreateUserDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int? RoleId { get; set; }
    public int? CreatedBy { get; set; }
}


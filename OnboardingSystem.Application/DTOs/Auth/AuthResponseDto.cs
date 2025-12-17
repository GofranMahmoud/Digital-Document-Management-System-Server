namespace OnboardingSystem.Application.DTOs.Auth;

public class AuthResponseDto
{
    public string Token { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public int UserId { get; set; }
    public string? RoleName { get; set; }
    public DateTime ExpiresAt { get; set; }
    public bool MustChangePassword { get; set; }
}


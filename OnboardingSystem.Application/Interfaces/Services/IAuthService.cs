using OnboardingSystem.Application.DTOs.Auth;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface IAuthService
{
    Task<AuthResponseDto> RegisterAsync(RegisterRequestDto registerDto);
    Task<AuthResponseDto?> LoginAsync(LoginRequestDto loginDto);
    Task<ChangePasswordResult> ChangePasswordAsync(int userId, ChangePasswordRequestDto changePasswordDto);
}


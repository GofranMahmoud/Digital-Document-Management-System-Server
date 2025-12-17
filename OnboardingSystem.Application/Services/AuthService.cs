using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.IdentityModel.Tokens;
using OnboardingSystem.Application.DTOs.Auth;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Entities.Users;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace OnboardingSystem.Application.Services;

public class AuthService( IAuthRepository _authRepository,
                          IConfiguration _configuration,
                          PasswordHasher<User> _passwordHasher,
                          ILogger<AuthService> _logger) : IAuthService
{
    public async Task<AuthResponseDto> RegisterAsync(RegisterRequestDto registerDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(RegisterAsync));

            var emailExists = await _authRepository.EmailExistsAsync(registerDto.Email);
            if (emailExists)
            {
                _logger.LogWarning("Email {Email} already exists", registerDto.Email);
                throw new InvalidOperationException($"Email {registerDto.Email} already exists.");
            }
            var tempUser = new User();

            var hashedPassword = _passwordHasher.HashPassword(tempUser, registerDto.Password);

            var user = new User
            {
                Email = registerDto.Email,
                PasswordHash = hashedPassword,
                DisplayName = registerDto.DisplayName,
                RoleId = registerDto.RoleId ?? 2,
                IsActive = true,
                IsFirstLogin = true, 
                CreatedAt = DateTime.UtcNow
            };

            var createdUser = await _authRepository.CreateUserAsync(user);

            var token = GenerateJwtToken(createdUser);
            var expiresAt = DateTime.UtcNow.AddHours(24); 

            var result = new AuthResponseDto
            {
                Token = token,
                Email = createdUser.Email,
                DisplayName = createdUser.DisplayName,
                UserId = createdUser.Id,
                RoleName = createdUser.Role?.Name,
                ExpiresAt = expiresAt,
                MustChangePassword = createdUser.IsFirstLogin ?? true 
            };

            _logger.LogInformation("End: {MethodName}", nameof(RegisterAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(RegisterAsync));
            throw;
        }
    }

    public async Task<AuthResponseDto?> LoginAsync(LoginRequestDto loginDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(LoginAsync));

            var user = await _authRepository.GetUserByEmailAsync(loginDto.Email);
            if (user == null || !user.IsActive)
            {
                _logger.LogWarning("User with email {Email} not found", loginDto.Email);
                return null;
            }

            var passwordHasher = new PasswordHasher<User>();
            var result = passwordHasher.VerifyHashedPassword(user, user.PasswordHash, loginDto.Password);
            if (result != PasswordVerificationResult.Success)
            {
                return null;
            }

            var token = GenerateJwtToken(user);

            bool mustChangePassword = user.IsFirstLogin ?? false; 

            return new AuthResponseDto
            {
                Token = token,
                Email = user.Email,
                DisplayName = user.DisplayName,
                UserId = user.Id,
                RoleName = user.Role?.Name,
                ExpiresAt = DateTime.UtcNow.AddHours(24), 
                MustChangePassword = mustChangePassword 
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(LoginAsync));
            throw;
        }
    }

    private string GenerateJwtToken(User user)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secretKey = jwtSettings["SecretKey"] ?? "YourSuperSecretKeyThatShouldBeAtLeast32CharactersLong!";
        var issuer = jwtSettings["Issuer"] ?? "OnboardingSystem";
        var audience = jwtSettings["Audience"] ?? "OnboardingSystem";
        var expirationMinutes = int.Parse(jwtSettings["ExpirationMinutes"] ?? "1440"); // Default 24 hours

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secretKey));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Name, user.DisplayName),
            new Claim("UserId", user.Id.ToString())
        };

        if (user.Role != null)
        {
            claims.Add(new Claim(ClaimTypes.Role, user.Role.Name));
        }

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public async Task<ChangePasswordResult> ChangePasswordAsync(int userId, ChangePasswordRequestDto changePasswordDto)
    {
        try
        {
            var user = await _authRepository.GetUserByIdAsync(userId);
            if (user == null)
            {
                return new ChangePasswordResult
                {
                    Success = false,
                    Message = "User not found."
                };
            }

            var passwordHasher = new PasswordHasher<User>();
            var verifyResult = passwordHasher.VerifyHashedPassword(
                user,
                user.PasswordHash,
                changePasswordDto.CurrentPassword
            );
            if (verifyResult != PasswordVerificationResult.Success)
            {
                return new ChangePasswordResult
                {
                    Success = false,
                    Message = "Current password is incorrect."
                };
            }

            if (changePasswordDto.NewPassword.Length < 8)
            {
                return new ChangePasswordResult
                {
                    Success = false,
                    Message = "New password must be at least 8 characters long."
                };
            }

            if (!HasRequiredComplexity(changePasswordDto.NewPassword))
            {
                return new ChangePasswordResult
                {
                    Success = false,
                    Message = "Password must contain at least one uppercase letter, one lowercase letter, one number, and one special character."
                };
            }
            user.PasswordHash = passwordHasher.HashPassword(user, changePasswordDto.NewPassword);

            user.IsFirstLogin = false;
            user.UpdatedAt = DateTime.UtcNow;

            await _authRepository.UpdateUserAsync(user);

            return new ChangePasswordResult
            {
                Success = true,
                Message = "Password changed successfully."
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error changing password for user {UserId}", userId);
            return new ChangePasswordResult
            {
                Success = false,
                Message = "An error occurred while changing the password."
            };
        }
    }

    private bool HasRequiredComplexity(string password)
    {
        return password.Any(char.IsUpper) &&
               password.Any(char.IsLower) &&
               password.Any(char.IsDigit) &&
               password.Any(ch => !char.IsLetterOrDigit(ch));
    }

}


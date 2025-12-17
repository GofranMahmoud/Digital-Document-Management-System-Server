using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Auth;
using OnboardingSystem.Application.Interfaces.Services;
using System.Security.Claims;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController( IAuthService _authService,
                             ILogger<AuthController> _logger) : ControllerBase
{
    [Authorize(Roles = "HR")]
    [HttpPost("register")]
    public async Task<ActionResult<AuthResponseDto>> Register([FromBody] RegisterRequestDto registerDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(Register));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for Register");
                return BadRequest(ModelState);
            }

            var result = await _authService.RegisterAsync(registerDto);

            _logger.LogInformation("End: {MethodName}", nameof(Register));
            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business logic error in {MethodName}", nameof(Register));
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(Register));
            return StatusCode(500, "An error occurred while registering the user.");
        }
    }

    [HttpPost("login")]
    public async Task<ActionResult<AuthResponseDto>> Login([FromBody] LoginRequestDto loginDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(Login));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for Login");
                return BadRequest(ModelState);
            }

            var result = await _authService.LoginAsync(loginDto);
            if (result == null)
            {
                _logger.LogWarning("Invalid login attempt for email {Email}", loginDto.Email);
                return Unauthorized("Invalid email or password.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(Login));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(Login));
            return StatusCode(500, "An error occurred while logging in.");
        }
    }

    [HttpPost("logout")]
    public ActionResult Logout()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(Logout));

            _logger.LogInformation("User logged out");

            _logger.LogInformation("End: {MethodName}", nameof(Logout));
            return Ok(new { message = "Logged out successfully" });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(Logout));
            return StatusCode(500, "An error occurred while logging out.");
        }
    }

    [HttpPost("change-password")]
    [Authorize] 
    public async Task<ActionResult> ChangePassword([FromBody] ChangePasswordRequestDto changePasswordDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(ChangePassword));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for ChangePassword");
                return BadRequest(ModelState);
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId) || !int.TryParse(currentUserId, out int userId))
            {
                _logger.LogWarning("Invalid user ID in token");
                return Unauthorized("Invalid authentication token.");
            }

            var result = await _authService.ChangePasswordAsync(userId, changePasswordDto);

            if (!result.Success)
            {
                _logger.LogWarning("Password change failed for user {UserId}: {Message}", userId, result.Message);
                return BadRequest(new { message = result.Message });
            }
            _logger.LogInformation("End: {MethodName} for user {UserId}", nameof(ChangePassword), userId);
            return Ok(new { message = "Password changed successfully" });
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized password change attempt");
            return Unauthorized(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(ChangePassword));
            return StatusCode(500, "An error occurred while changing the password.");
        }
    }
}

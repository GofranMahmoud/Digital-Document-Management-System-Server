using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Users;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Application.Interfaces.Services;
using System.Security.Claims;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class UserController (IUserService _userService,
                             IUserMapping _userMapping,
                             ILogger<UserController> _logger) : ControllerBase
{
    
    [HttpGet]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<List<UserDto>>> GetAllUsers()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllUsers));

            var users = await _userService.GetAllUsersAsync();
            var result = users.Select(_userMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllUsers));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllUsers));
            return StatusCode(500, "An error occurred while retrieving users.");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<UserDto>> GetUserById(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetUserById));

            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with id {Id} not found", id);
                return NotFound($"User with id {id} not found.");
            }

            var result = _userMapping.MapToDto(user);

            _logger.LogInformation("End: {MethodName}", nameof(GetUserById));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetUserById));
            return StatusCode(500, "An error occurred while retrieving the user.");
        }
    }

    [HttpGet("email/{email}")]
    public async Task<ActionResult<UserDto>> GetUserByEmail(string email)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetUserByEmail));

            var user = await _userService.GetUserByEmailAsync(email);
            if (user == null)
            {
                _logger.LogWarning("User with email {Email} not found", email);
                return NotFound($"User with email {email} not found.");
            }

            var result = _userMapping.MapToDto(user);

            _logger.LogInformation("End: {MethodName}", nameof(GetUserByEmail));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetUserByEmail));
            return StatusCode(500, "An error occurred while retrieving the user.");
        }
    }

    [HttpPost]
    [Authorize(Roles = "Admin,HR")]
    public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateUser));

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (string.IsNullOrEmpty(currentUserId) || !int.TryParse(currentUserId, out int userId))
            {
                return Unauthorized("Invalid authentication token.");
            }

            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);
            if (currentUserRole == "HR" && createDto.RoleId.HasValue && createDto.RoleId != 2)
            {
                _logger.LogWarning("HR user {UserId} attempted to create user with roleId {RoleId}", userId, createDto.RoleId);
                return Forbid("HR users can only create Employee users.");
            }

            var emailExists = await _userService.CheckIfUserExistsAsync(createDto.Email);
            if (emailExists)
            {
                _logger.LogWarning("Email {Email} already exists", createDto.Email);
                return Conflict($"Email {createDto.Email} already exists.");
            }

            var user = new OnboardingSystem.Domain.Entities.Users.User
            {
                FirstName = createDto.FirstName,
                SecondName = createDto.SecondName,
                ThirdName = createDto.ThirdName,
                LastName = createDto.LastName,
                PhoneNumber = createDto.PhoneNumber,
                PhoneNumberConfirmed = false,
                Email = createDto.Email,
                EmailConfirmed = false, 
                DisplayName = createDto.DisplayName,
                HireDate = createDto.HireDate,
                Status = createDto.Status,
                RoleId = createDto.RoleId,
                DepartmentId = createDto.DepartmentId,
                PasswordHash = string.Empty, 
                IsActive = true,
                IsFirstLogin = true, 
                CreatedAt = DateTime.UtcNow,
                CreatedBy = createDto.CreatedBy ?? userId
            };

            var passwordHasher = new Microsoft.AspNetCore.Identity.PasswordHasher<OnboardingSystem.Domain.Entities.Users.User>();
            user.PasswordHash = passwordHasher.HashPassword(user, createDto.Password);

            var createdUser = await _userService.CreateUserAsync(user);
            var result = _userMapping.MapToDto(createdUser);

            _logger.LogInformation("End: {MethodName}", nameof(CreateUser));
            return CreatedAtAction(nameof(GetUserById), new { id = result.Id }, result);

        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateUser));
            return StatusCode(500, "An error occurred while creating the user.");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<UserDto>> UpdateUser(int id, [FromBody] UpdateUserDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateUser));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateUser");
                return BadRequest(ModelState);
            }

            var user = await _userService.GetUserByIdAsync(id);
            if (user == null)
            {
                _logger.LogWarning("User with id {Id} not found", id);
                return NotFound($"User with id {id} not found.");
            }

            if (user.Email.ToUpper() != updateDto.Email.ToUpper())
            {
                var emailExists = await _userService.CheckIfUserExistsAsync(updateDto.Email);
                if (emailExists)
                {
                    _logger.LogWarning("Email {Email} already exists", updateDto.Email);
                    return Conflict($"Email {updateDto.Email} already exists.");
                }
            }

            user.Email = updateDto.Email;
            user.DisplayName = updateDto.DisplayName;
            user.IsActive = updateDto.IsActive;
            user.RoleId = updateDto.RoleId;
            user.UpdatedAt = DateTime.UtcNow;
            user.UpdatedBy = updateDto.UpdatedBy;

            if (!string.IsNullOrWhiteSpace(updateDto.Password))
            {
                var passwordHasher = new Microsoft.AspNetCore.Identity.PasswordHasher<OnboardingSystem.Domain.Entities.Users.User>();
                user.PasswordHash = passwordHasher.HashPassword(user, updateDto.Password);
            }

            var updatedUser = await _userService.UpdateUserAsync(user);

            var result = _userMapping.MapToDto(updatedUser);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateUser));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateUser));
            return StatusCode(500, "An error occurred while updating the user.");
        }
    }

    [HttpGet("check-email/{email}")]
    public async Task<ActionResult<bool>> CheckEmailExists(string email)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CheckEmailExists));

            var exists = await _userService.CheckIfUserExistsAsync(email);

            _logger.LogInformation("End: {MethodName}", nameof(CheckEmailExists));
            return Ok(exists);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CheckEmailExists));
            return StatusCode(500, "An error occurred while checking email existence.");
        }
    }
}


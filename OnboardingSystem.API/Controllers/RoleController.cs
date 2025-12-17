using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Roles;
using OnboardingSystem.Application.Interfaces.Services;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,HR")]

public class RoleController (IRoleService _roleService ,
                             ILogger<RoleController> _logger): ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<RoleDto>>> GetAllRoles()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllRoles));

            var roles = await _roleService.GetAllRolesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllRoles));
            return Ok(roles);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllRoles));
            return StatusCode(500, "An error occurred while retrieving roles.");
        }
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<RoleDto>> GetRoleById(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetRoleById));

            var role = await _roleService.GetRoleByIdAsync(id);
            if (role == null)
            {
                _logger.LogWarning("Role with id {Id} not found", id);
                return NotFound($"Role with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetRoleById));
            return Ok(role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetRoleById));
            return StatusCode(500, "An error occurred while retrieving the role.");
        }
    }

    [HttpGet("name/{name}")]
    public async Task<ActionResult<RoleDto>> GetRoleByName(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetRoleByName));

            var role = await _roleService.GetRoleByNameAsync(name);
            if (role == null)
            {
                _logger.LogWarning("Role with name {Name} not found", name);
                return NotFound($"Role with name {name} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetRoleByName));
            return Ok(role);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetRoleByName));
            return StatusCode(500, "An error occurred while retrieving the role.");
        }
    }

    [HttpPost]
    public async Task<ActionResult<RoleDto>> CreateRole([FromBody] CreateRoleDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateRole));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateRole");
                return BadRequest(ModelState);
            }

            var role = await _roleService.CreateRoleAsync(createDto);

            _logger.LogInformation("End: {MethodName}", nameof(CreateRole));
            return CreatedAtAction(nameof(GetRoleById), new { id = role.Id }, role);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation in {MethodName}", nameof(CreateRole));
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateRole));
            return StatusCode(500, "An error occurred while creating the role.");
        }
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<RoleDto>> UpdateRole(int id, [FromBody] UpdateRoleDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateRole));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateRole");
                return BadRequest(ModelState);
            }

            var role = await _roleService.UpdateRoleAsync(id, updateDto);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateRole));
            return Ok(role);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Role not found in {MethodName}", nameof(UpdateRole));
            return NotFound(ex.Message);
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation in {MethodName}", nameof(UpdateRole));
            return Conflict(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateRole));
            return StatusCode(500, "An error occurred while updating the role.");
        }
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteRole(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteRole));

            var deleted = await _roleService.DeleteRoleAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("Role with id {Id} not found for deletion", id);
                return NotFound($"Role with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(DeleteRole));
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            _logger.LogWarning(ex, "Business rule violation in {MethodName}", nameof(DeleteRole));
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteRole));
            return StatusCode(500, "An error occurred while deleting the role.");
        }
    }

    [HttpGet("check-name/{name}")]
    public async Task<ActionResult<bool>> CheckNameExists(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CheckNameExists));

            var exists = await _roleService.CheckIfNameExistsAsync(name);

            _logger.LogInformation("End: {MethodName}", nameof(CheckNameExists));
            return Ok(exists);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CheckNameExists));
            return StatusCode(500, "An error occurred while checking name existence.");
        }
    }
}


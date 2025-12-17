using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Roles;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Entities.Roles;

namespace OnboardingSystem.Application.Services;

public class RoleService (IRoleRepository _roleRepository,
                          IRoleMapping _roleMapping,
                          ILogger<RoleService> _logger): IRoleService
{
 
    public async Task<RoleDto> CreateRoleAsync(CreateRoleDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateRoleAsync));

            var nameExists = await _roleRepository.NameExistsAsync(createDto.Name);
            if (nameExists)
            {
                _logger.LogWarning("Role name {Name} already exists", createDto.Name);
                throw new InvalidOperationException($"Role name {createDto.Name} already exists.");
            }

            var role = new Role
            {
                Name = createDto.Name,
                Description = createDto.Description,
                CreatedAt = DateTime.UtcNow,
            };

            var createdRole = await _roleRepository.AddAsync(role);

            var result = _roleMapping.MapToDto(createdRole);

            _logger.LogInformation("End: {MethodName}", nameof(CreateRoleAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateRoleAsync));
            throw;
        }
    }

    public async Task<RoleDto> UpdateRoleAsync(int id, UpdateRoleDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateRoleAsync));

            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null)
            {
                _logger.LogWarning("Role with id {Id} not found", id);
                throw new KeyNotFoundException($"Role with id {id} not found.");
            }

            if (role.Name.ToUpper() != updateDto.Name.ToUpper())
            {
                var nameExists = await _roleRepository.NameExistsAsync(updateDto.Name);
                if (nameExists)
                {
                    _logger.LogWarning("Role name {Name} already exists", updateDto.Name);
                    throw new InvalidOperationException($"Role name {updateDto.Name} already exists.");
                }
            }

            role.Name = updateDto.Name;
            role.Description = updateDto.Description;
            role.UpdatedAt = DateTime.UtcNow;

            var updatedRole = await _roleRepository.UpdateAsync(role);

            var result = _roleMapping.MapToDto(updatedRole);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateRoleAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateRoleAsync));
            throw;
        }
    }

    public async Task<bool> DeleteRoleAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteRoleAsync));

            var role = await _roleRepository.GetByIdAsync(id);
            if (role != null && role.Users.Any())
            {
                _logger.LogWarning("Cannot delete role {Id} because it has users", id);
                throw new InvalidOperationException($"Cannot delete role because it has {role.Users.Count} user(s).");
            }

            var result = await _roleRepository.DeleteAsync(id);

            _logger.LogInformation("End: {MethodName}", nameof(DeleteRoleAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteRoleAsync));
            throw;
        }
    }

    public async Task<RoleDto?> GetRoleByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetRoleByIdAsync));

            var role = await _roleRepository.GetByIdAsync(id);
            if (role == null)
            {
                _logger.LogInformation("End: {MethodName} - Role not found", nameof(GetRoleByIdAsync));
                return null;
            }

            var result = _roleMapping.MapToDto(role);

            _logger.LogInformation("End: {MethodName}", nameof(GetRoleByIdAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetRoleByIdAsync));
            throw;
        }
    }

    public async Task<RoleDto?> GetRoleByNameAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetRoleByNameAsync));

            var role = await _roleRepository.GetByNameAsync(name);
            if (role == null)
            {
                _logger.LogInformation("End: {MethodName} - Role not found", nameof(GetRoleByNameAsync));
                return null;
            }

            var result = _roleMapping.MapToDto(role);

            _logger.LogInformation("End: {MethodName}", nameof(GetRoleByNameAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetRoleByNameAsync));
            throw;
        }
    }

    public async Task<List<RoleDto>> GetAllRolesAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllRolesAsync));

            var roles = await _roleRepository.GetAllAsync();
            var result = roles.Select(_roleMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllRolesAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllRolesAsync));
            throw;
        }
    }

    public async Task<bool> CheckIfNameExistsAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CheckIfNameExistsAsync));

            var exists = await _roleRepository.NameExistsAsync(name);

            _logger.LogInformation("End: {MethodName}", nameof(CheckIfNameExistsAsync));
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CheckIfNameExistsAsync));
            throw;
        }
    }

}


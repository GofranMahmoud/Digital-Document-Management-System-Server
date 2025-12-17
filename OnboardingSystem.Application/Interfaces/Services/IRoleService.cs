using OnboardingSystem.Application.DTOs.Roles;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface IRoleService
{
    Task<RoleDto> CreateRoleAsync(CreateRoleDto createDto);
    Task<RoleDto> UpdateRoleAsync(int id, UpdateRoleDto updateDto);
    Task<bool> DeleteRoleAsync(int id);
    Task<RoleDto?> GetRoleByIdAsync(int id);
    Task<RoleDto?> GetRoleByNameAsync(string name);
    Task<List<RoleDto>> GetAllRolesAsync();
    Task<bool> CheckIfNameExistsAsync(string name);
}


using OnboardingSystem.Application.DTOs.Roles;
using OnboardingSystem.Domain.Entities.Roles;

namespace OnboardingSystem.Application.Interfaces.Mapping;

public interface IRoleMapping
{
    RoleDto MapToDto(Role role);
}


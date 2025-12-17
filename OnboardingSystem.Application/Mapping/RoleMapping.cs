using OnboardingSystem.Application.DTOs.Roles;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Domain.Entities.Roles;

namespace OnboardingSystem.Application.Mapping;

public class RoleMapping : IRoleMapping
{
    public RoleDto MapToDto(Role role)
    {
        return new RoleDto
        {
            Id = role.Id,
            Name = role.Name,
            Description = role.Description,
            UserCount = role.Users?.Count ?? 0,
            CreatedAt = role.CreatedAt,
            UpdatedAt = role.UpdatedAt
        };
    }
}


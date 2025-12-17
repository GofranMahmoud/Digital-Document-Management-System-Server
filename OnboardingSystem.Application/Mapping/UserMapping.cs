using OnboardingSystem.Application.DTOs.Users;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Domain.Entities.Users;

namespace OnboardingSystem.Application.Mapping;

public class UserMapping : IUserMapping
{
    public UserDto MapToDto(User user)
    {
        return new UserDto
        {
            Id = user.Id,
            FirstName = user.FirstName,
            SecondName = user.SecondName,
            ThirdName = user.ThirdName,
            LastName = user.LastName,
            Email = user.Email,
            PhoneNumber = user.PhoneNumber,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed,
            EmailConfirmed = user.EmailConfirmed,
            DisplayName = user.DisplayName,
            HireDate = user.HireDate,
            IsActive = user.IsActive,
            DepartmentId = user.DepartmentId,
            DepartmentName = user.Department?.Name,
            RoleId = user.RoleId,
            RoleName = user.Role?.Name,
            Status = user.Status,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt,
            LastLoginAt = user.LastLoginAt
        };
    }
}

using OnboardingSystem.Application.DTOs.Users;
using OnboardingSystem.Domain.Entities.Users;

namespace OnboardingSystem.Application.Interfaces.Mapping;

public interface IUserMapping
{
    UserDto MapToDto(User user);
}


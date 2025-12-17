using OnboardingSystem.Application.DTOs.Departments;
using OnboardingSystem.Domain.Entities.Departments;

namespace OnboardingSystem.Application.Interfaces.Mapping;

public interface IDepartmentMapping
{
    DepartmentDto MapToDto(Department department);
}


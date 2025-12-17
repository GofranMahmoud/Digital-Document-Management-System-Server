using OnboardingSystem.Application.DTOs.Departments;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Domain.Entities.Departments;

namespace OnboardingSystem.Application.Mapping;

public class DepartmentMapping : IDepartmentMapping
{
    public DepartmentDto MapToDto(Department department)
    {
        return new DepartmentDto
        {
            Id = department.Id,
            Name = department.Name,
            IsActive = department.IsActive,
            EmployeeCount = department.Employees?.Count ?? 0,
            CreatedAt = department.CreatedAt,
            UpdatedAt = department.UpdatedAt
        };
    }
}


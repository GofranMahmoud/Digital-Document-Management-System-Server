using OnboardingSystem.Application.DTOs.EmployeeTasks;
using OnboardingSystem.Domain.Entities.EmployeeTasks;

namespace OnboardingSystem.Application.Interfaces.Mapping;

public interface IEmployeeTaskMapping
{
    EmployeeTaskDto MapToDto(EmployeeTask employeeTask);
}


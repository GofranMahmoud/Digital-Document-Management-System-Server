using OnboardingSystem.Application.DTOs.EmployeeTasks;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Domain.Entities.EmployeeTasks;
using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Application.Mapping;

public class EmployeeTaskMapping : IEmployeeTaskMapping
{
    public EmployeeTaskDto MapToDto(EmployeeTask employeeTask)
    {
        return new EmployeeTaskDto
        {
            Id = employeeTask.Id,
            EmployeeId = employeeTask.UserId,
            EmployeeName = $"{employeeTask.User?.FirstName} {employeeTask.User?.LastName}".Trim(),
            TaskTemplateId = employeeTask.TaskTemplateId ?? 0,
            TaskTemplateName = employeeTask.TaskTemplate?.Name ?? string.Empty,
            Title = employeeTask.Title,
            Description = employeeTask.Description,
            Status = employeeTask.Status,
            DueDate = employeeTask.DueDate,
            CompletedAt = employeeTask.CompletedAt,
            DocumentCount = employeeTask.Documents?.Count ?? 0,
            CreatedAt = employeeTask.CreatedAt,
            UpdatedAt = employeeTask.UpdatedAt
        };
    }
}


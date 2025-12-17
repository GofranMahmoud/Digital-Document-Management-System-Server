using OnboardingSystem.Application.DTOs.TaskTemplates;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Domain.Entities.TaskTemplates;

namespace OnboardingSystem.Application.Mapping;

public class TaskTemplateMapping : ITaskTemplateMapping
{
    public TaskTemplateDto MapToDto(TaskTemplate taskTemplate)
    {
        return new TaskTemplateDto
        {
            Id = taskTemplate.Id,
            Name = taskTemplate.Name,
            Description = taskTemplate.Description,
            RequiresDocument = taskTemplate.RequiresDocument,
            IsActive = taskTemplate.IsActive,
            DefaultDueDays = taskTemplate.DefaultDueDays,
            TaskCount = taskTemplate.EmployeeTasks?.Count ?? 0,
            CreatedAt = taskTemplate.CreatedAt,
            UpdatedAt = taskTemplate.UpdatedAt
        };
    }
}


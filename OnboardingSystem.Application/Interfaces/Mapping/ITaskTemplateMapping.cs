using OnboardingSystem.Application.DTOs.TaskTemplates;
using OnboardingSystem.Domain.Entities.TaskTemplates;

namespace OnboardingSystem.Application.Interfaces.Mapping;

public interface ITaskTemplateMapping
{
    TaskTemplateDto MapToDto(TaskTemplate taskTemplate);
}


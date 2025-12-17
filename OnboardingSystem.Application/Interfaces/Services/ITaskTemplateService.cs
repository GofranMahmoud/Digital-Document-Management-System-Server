using OnboardingSystem.Application.DTOs.TaskTemplates;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface ITaskTemplateService
{
    Task<TaskTemplateDto> CreateTaskTemplateAsync(CreateTaskTemplateDto createDto);
    Task<TaskTemplateDto> UpdateTaskTemplateAsync(int id, UpdateTaskTemplateDto updateDto);
    Task<bool> DeleteTaskTemplateAsync(int id);
    Task<TaskTemplateDto?> GetTaskTemplateByIdAsync(int id);
    Task<TaskTemplateDto?> GetTaskTemplateByNameAsync(string name);
    Task<List<TaskTemplateDto>> GetAllTaskTemplatesAsync();
    Task<List<TaskTemplateDto>> GetActiveTaskTemplatesAsync();
    Task<bool> CheckIfNameExistsAsync(string name);
}


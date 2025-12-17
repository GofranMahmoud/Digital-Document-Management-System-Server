using OnboardingSystem.Domain.Entities.TaskTemplates;

namespace OnboardingSystem.Application.Interfaces.Repositories;

public interface ITaskTemplateRepository
{
    Task<TaskTemplate> AddAsync(TaskTemplate taskTemplate);
    Task<TaskTemplate> UpdateAsync(TaskTemplate taskTemplate);
    Task<bool> DeleteAsync(int id);
    Task<TaskTemplate?> GetByIdAsync(int id);
    Task<TaskTemplate?> GetByNameAsync(string name);
    Task<bool> NameExistsAsync(string name);
    Task<List<TaskTemplate>> GetAllAsync();
    Task<List<TaskTemplate>> GetActiveTemplatesAsync();
}


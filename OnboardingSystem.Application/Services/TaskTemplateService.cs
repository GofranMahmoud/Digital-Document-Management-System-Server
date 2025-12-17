using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.TaskTemplates;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Entities.TaskTemplates;

namespace OnboardingSystem.Application.Services;

public class TaskTemplateService (ITaskTemplateRepository _taskTemplateRepository ,
                                  ITaskTemplateMapping _taskTemplateMapping,
                                  ILogger<TaskTemplateService> _logger) : ITaskTemplateService
{
    public async Task<TaskTemplateDto> CreateTaskTemplateAsync(CreateTaskTemplateDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateTaskTemplateAsync));

            var nameExists = await _taskTemplateRepository.NameExistsAsync(createDto.Name);
            if (nameExists)
            {
                _logger.LogWarning("TaskTemplate name {Name} already exists", createDto.Name);
                throw new InvalidOperationException($"TaskTemplate name {createDto.Name} already exists.");
            }

            var taskTemplate = new TaskTemplate
            {
                Name = createDto.Name,
                Description = createDto.Description,
                RequiresDocument = createDto.RequiresDocument,
                IsActive = true,
                DefaultDueDays = createDto.DefaultDueDays,
                CreatedAt = DateTime.UtcNow,
            };

            var createdTemplate = await _taskTemplateRepository.AddAsync(taskTemplate);

            var result = _taskTemplateMapping.MapToDto(createdTemplate);

            _logger.LogInformation("End: {MethodName}", nameof(CreateTaskTemplateAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateTaskTemplateAsync));
            throw;
        }
    }

    public async Task<TaskTemplateDto> UpdateTaskTemplateAsync(int id, UpdateTaskTemplateDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateTaskTemplateAsync));

            var taskTemplate = await _taskTemplateRepository.GetByIdAsync(id);
            if (taskTemplate == null)
            {
                _logger.LogWarning("TaskTemplate with id {Id} not found", id);
                throw new KeyNotFoundException($"TaskTemplate with id {id} not found.");
            }

            if (taskTemplate.Name.ToUpper() != updateDto.Name.ToUpper())
            {
                var nameExists = await _taskTemplateRepository.NameExistsAsync(updateDto.Name);
                if (nameExists)
                {
                    _logger.LogWarning("TaskTemplate name {Name} already exists", updateDto.Name);
                    throw new InvalidOperationException($"TaskTemplate name {updateDto.Name} already exists.");
                }
            }

            taskTemplate.Name = updateDto.Name;
            taskTemplate.Description = updateDto.Description;
            taskTemplate.RequiresDocument = updateDto.RequiresDocument;
            taskTemplate.IsActive = updateDto.IsActive;
            taskTemplate.DefaultDueDays = updateDto.DefaultDueDays;
            taskTemplate.UpdatedAt = DateTime.UtcNow;

            var updatedTemplate = await _taskTemplateRepository.UpdateAsync(taskTemplate);

            var result = _taskTemplateMapping.MapToDto(updatedTemplate);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateTaskTemplateAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateTaskTemplateAsync));
            throw;
        }
    }

    public async Task<bool> DeleteTaskTemplateAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteTaskTemplateAsync));

            var result = await _taskTemplateRepository.DeleteAsync(id);

            _logger.LogInformation("End: {MethodName}", nameof(DeleteTaskTemplateAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteTaskTemplateAsync));
            throw;
        }
    }

    public async Task<TaskTemplateDto?> GetTaskTemplateByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTaskTemplateByIdAsync));

            var taskTemplate = await _taskTemplateRepository.GetByIdAsync(id);
            if (taskTemplate == null)
            {
                _logger.LogInformation("End: {MethodName} - TaskTemplate not found", nameof(GetTaskTemplateByIdAsync));
                return null;
            }

            var result = _taskTemplateMapping.MapToDto(taskTemplate);

            _logger.LogInformation("End: {MethodName}", nameof(GetTaskTemplateByIdAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTaskTemplateByIdAsync));
            throw;
        }
    }

    public async Task<TaskTemplateDto?> GetTaskTemplateByNameAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTaskTemplateByNameAsync));

            var taskTemplate = await _taskTemplateRepository.GetByNameAsync(name);
            if (taskTemplate == null)
            {
                _logger.LogInformation("End: {MethodName} - TaskTemplate not found", nameof(GetTaskTemplateByNameAsync));
                return null;
            }

            var result = _taskTemplateMapping.MapToDto(taskTemplate);

            _logger.LogInformation("End: {MethodName}", nameof(GetTaskTemplateByNameAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTaskTemplateByNameAsync));
            throw;
        }
    }

    public async Task<List<TaskTemplateDto>> GetAllTaskTemplatesAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllTaskTemplatesAsync));

            var taskTemplates = await _taskTemplateRepository.GetAllAsync();
            var result = taskTemplates.Select(_taskTemplateMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllTaskTemplatesAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllTaskTemplatesAsync));
            throw;
        }
    }

    public async Task<List<TaskTemplateDto>> GetActiveTaskTemplatesAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetActiveTaskTemplatesAsync));

            var taskTemplates = await _taskTemplateRepository.GetActiveTemplatesAsync();
            var result = taskTemplates.Select(_taskTemplateMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetActiveTaskTemplatesAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetActiveTaskTemplatesAsync));
            throw;
        }
    }

    public async Task<bool> CheckIfNameExistsAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CheckIfNameExistsAsync));

            var exists = await _taskTemplateRepository.NameExistsAsync(name);

            _logger.LogInformation("End: {MethodName}", nameof(CheckIfNameExistsAsync));
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CheckIfNameExistsAsync));
            throw;
        }
    }

}


using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.Interfaces.Data;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Domain.Entities.TaskTemplates;

namespace OnboardingSystem.Infrastructure.Repositories;

public class TaskTemplateRepository ( IOnboardingDbContext _context,
                                      ILogger<TaskTemplateRepository> _logger): ITaskTemplateRepository
{
    public async Task<TaskTemplate> AddAsync(TaskTemplate taskTemplate)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(AddAsync));

            await _context.TaskTemplates.AddAsync(taskTemplate);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(AddAsync));
            return taskTemplate;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(AddAsync));
            throw;
        }
    }

    public async Task<TaskTemplate> UpdateAsync(TaskTemplate taskTemplate)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateAsync));

            _context.TaskTemplates.Update(taskTemplate);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(UpdateAsync));
            return taskTemplate;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateAsync));
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteAsync));

            var taskTemplate = await _context.TaskTemplates.FindAsync(id);
            if (taskTemplate == null)
            {
                _logger.LogWarning("TaskTemplate with id {Id} not found", id);
                return false;
            }

            _context.TaskTemplates.Remove(taskTemplate);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(DeleteAsync));
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteAsync));
            throw;
        }
    }

    public async Task<TaskTemplate?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByIdAsync));

            var taskTemplate = await _context.TaskTemplates
                .Include(t => t.EmployeeTasks)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            _logger.LogInformation("End: {MethodName}", nameof(GetByIdAsync));
            return taskTemplate;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByIdAsync));
            throw;
        }
    }

    public async Task<TaskTemplate?> GetByNameAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByNameAsync));

            var taskTemplate = await _context.TaskTemplates
                .Include(t => t.EmployeeTasks)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name.ToUpper() == name.ToUpper());

            _logger.LogInformation("End: {MethodName}", nameof(GetByNameAsync));
            return taskTemplate;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByNameAsync));
            throw;
        }
    }

    public async Task<bool> NameExistsAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(NameExistsAsync));

            var exists = await _context.TaskTemplates
                .AsNoTracking()
                .AnyAsync(x => x.Name.ToUpper() == name.ToUpper());

            _logger.LogInformation("End: {MethodName}", nameof(NameExistsAsync));
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(NameExistsAsync));
            throw;
        }
    }

    public async Task<List<TaskTemplate>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllAsync));

            var taskTemplates = await _context.TaskTemplates
                .Include(t => t.EmployeeTasks)
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllAsync));
            return taskTemplates;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllAsync));
            throw;
        }
    }

    public async Task<List<TaskTemplate>> GetActiveTemplatesAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetActiveTemplatesAsync));

            var taskTemplates = await _context.TaskTemplates
                .Include(t => t.EmployeeTasks)
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetActiveTemplatesAsync));
            return taskTemplates;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetActiveTemplatesAsync));
            throw;
        }
    }
}


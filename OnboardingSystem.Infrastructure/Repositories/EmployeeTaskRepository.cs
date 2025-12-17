using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.Interfaces.Data;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Domain.Entities.EmployeeTasks;
using OnboardingSystem.Domain.Enums;
using TaskStatus = OnboardingSystem.Domain.Enums.TaskStatus;

namespace OnboardingSystem.Infrastructure.Repositories;

public class EmployeeTaskRepository (IOnboardingDbContext _context ,
                                     ILogger<EmployeeTaskRepository> _logger) : IEmployeeTaskRepository
{
   
    public async Task<EmployeeTask> AddAsync(EmployeeTask employeeTask)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(AddAsync));

            await _context.EmployeeTasks.AddAsync(employeeTask);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(AddAsync));
            return employeeTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(AddAsync));
            throw;
        }
    }

    public async Task<EmployeeTask> UpdateAsync(EmployeeTask employeeTask)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateAsync));

            _context.EmployeeTasks.Update(employeeTask);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(UpdateAsync));
            return employeeTask;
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

            var employeeTask = await _context.EmployeeTasks.FindAsync(id);
            if (employeeTask == null)
            {
                _logger.LogWarning("EmployeeTask with id {Id} not found", id);
                return false;
            }

            _context.EmployeeTasks.Remove(employeeTask);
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

    public async Task<EmployeeTask?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByIdAsync));

            var employeeTask = await _context.EmployeeTasks
                .Include(t => t.User)
                .Include(t => t.TaskTemplate)
                .Include(t => t.Documents)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            _logger.LogInformation("End: {MethodName}", nameof(GetByIdAsync));
            return employeeTask;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByIdAsync));
            throw;
        }
    }

    public async Task<List<EmployeeTask>> GetByEmployeeIdAsync(int employeeId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByEmployeeIdAsync));

            var tasks = await _context.EmployeeTasks
                .Include(t => t.User)
                .Include(t => t.TaskTemplate)
                .Include(t => t.Documents)
                .AsNoTracking()
                .Where(x => x.UserId == employeeId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetByEmployeeIdAsync));
            return tasks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByEmployeeIdAsync));
            throw;
        }
    }

    public async Task<List<EmployeeTask>> GetByStatusAsync(TaskStatus status)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByStatusAsync));

            var tasks = await _context.EmployeeTasks
                .Include(t => t.User)
                .Include(t => t.TaskTemplate)
                .Include(t => t.Documents)
                .AsNoTracking()
                .Where(x => x.Status == status)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetByStatusAsync));
            return tasks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByStatusAsync));
            throw;
        }
    }

    public async Task<List<EmployeeTask>> GetByTaskTemplateIdAsync(int taskTemplateId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByTaskTemplateIdAsync));

            var tasks = await _context.EmployeeTasks
                .Include(t => t.User)
                .Include(t => t.TaskTemplate)
                .Include(t => t.Documents)
                .AsNoTracking()
                .Where(x => x.TaskTemplateId == taskTemplateId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetByTaskTemplateIdAsync));
            return tasks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByTaskTemplateIdAsync));
            throw;
        }
    }

    public async Task<List<EmployeeTask>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllAsync));

            var tasks = await _context.EmployeeTasks
                .Include(t => t.User)
                .Include(t => t.TaskTemplate)
                .Include(t => t.Documents)
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllAsync));
            return tasks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllAsync));
            throw;
        }
    }

    public async Task<List<EmployeeTask>> GetOverdueTasksAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetOverdueTasksAsync));

            var now = DateTime.UtcNow;
            var tasks = await _context.EmployeeTasks
                .Include(t => t.User)
                .Include(t => t.TaskTemplate)
                .Include(t => t.Documents)
                .AsNoTracking()
                .Where(x => x.DueDate.HasValue && 
                           x.DueDate.Value < now && 
                           x.Status != TaskStatus.Completed && 
                           x.Status != TaskStatus.Canceled)
                .OrderBy(x => x.DueDate)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetOverdueTasksAsync));
            return tasks;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetOverdueTasksAsync));
            throw;
        }
    }
}


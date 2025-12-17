using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.EmployeeTasks;
using OnboardingSystem.Application.DTOs.Search;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Entities.EmployeeTasks;
using OnboardingSystem.Domain.Enums;
using TaskStatus = OnboardingSystem.Domain.Enums.TaskStatus;

namespace OnboardingSystem.Application.Services;

public class EmployeeTaskService( IEmployeeTaskRepository _employeeTaskRepository,
                                  IUserRepository _userRepository,
                                  ITaskTemplateRepository _taskTemplateRepository,
                                  IDocumentRepository _documentRepository,
                                  IEmployeeTaskMapping _employeeTaskMapping,
                                  ILogger<EmployeeTaskService> _logger) : IEmployeeTaskService
{
    
    public async Task<EmployeeTaskDto> CreateEmployeeTaskAsync(CreateEmployeeTaskDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateEmployeeTaskAsync));

            var employee = await _userRepository.GetByIdAsync(createDto.EmployeeId);
            if (employee == null)
            {
                _logger.LogWarning("Employee with id {Id} not found", createDto.EmployeeId);
                throw new KeyNotFoundException($"Employee with id {createDto.EmployeeId} not found.");
            }

            var taskTemplate = await _taskTemplateRepository.GetByIdAsync(createDto.TaskTemplateId);
            if (taskTemplate == null)
            {
                _logger.LogWarning("TaskTemplate with id {Id} not found", createDto.TaskTemplateId);
                throw new KeyNotFoundException($"TaskTemplate with id {createDto.TaskTemplateId} not found.");
            }

            var employeeTask = new EmployeeTask
            {
                UserId = createDto.EmployeeId,
                TaskTemplateId = createDto.TaskTemplateId,
                Title = createDto.Title,
                Description = createDto.Description,
                Status = TaskStatus.Pending,
                DueDate = createDto.DueDate,
                CreatedAt = DateTime.UtcNow,
            };

            var createdTask = await _employeeTaskRepository.AddAsync(employeeTask);

            var result = _employeeTaskMapping.MapToDto(createdTask);

            _logger.LogInformation("End: {MethodName}", nameof(CreateEmployeeTaskAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateEmployeeTaskAsync));
            throw;
        }
    }

    public async Task<EmployeeTaskDto> UpdateEmployeeTaskAsync(int id, UpdateEmployeeTaskDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateEmployeeTaskAsync));

            var employeeTask = await _employeeTaskRepository.GetByIdAsync(id);
            if (employeeTask == null)
            {
                _logger.LogWarning("EmployeeTask with id {Id} not found", id);
                throw new KeyNotFoundException($"EmployeeTask with id {id} not found.");
            }

            employeeTask.Title = updateDto.Title;
            employeeTask.Description = updateDto.Description;
            employeeTask.Status = updateDto.Status;
            employeeTask.DueDate = updateDto.DueDate;
            employeeTask.UpdatedAt = DateTime.UtcNow;

            if (updateDto.Status == TaskStatus.Completed && !employeeTask.CompletedAt.HasValue)
            {
                employeeTask.CompletedAt = DateTime.UtcNow;
            }
            else if (updateDto.Status != TaskStatus.Completed)
            {
                employeeTask.CompletedAt = null;
            }

            var updatedTask = await _employeeTaskRepository.UpdateAsync(employeeTask);

            var result = _employeeTaskMapping.MapToDto(updatedTask);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateEmployeeTaskAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateEmployeeTaskAsync));
            throw;
        }
    }

    public async Task<bool> DeleteEmployeeTaskAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteEmployeeTaskAsync));

            var result = await _employeeTaskRepository.DeleteAsync(id);

            _logger.LogInformation("End: {MethodName}", nameof(DeleteEmployeeTaskAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteEmployeeTaskAsync));
            throw;
        }
    }

    public async Task<EmployeeTaskDto?> GetEmployeeTaskByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetEmployeeTaskByIdAsync));

            var employeeTask = await _employeeTaskRepository.GetByIdAsync(id);
            if (employeeTask == null)
            {
                _logger.LogInformation("End: {MethodName} - EmployeeTask not found", nameof(GetEmployeeTaskByIdAsync));
                return null;
            }

            var result = _employeeTaskMapping.MapToDto(employeeTask);

            _logger.LogInformation("End: {MethodName}", nameof(GetEmployeeTaskByIdAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetEmployeeTaskByIdAsync));
            throw;
        }
    }

    public async Task<List<EmployeeTaskDto>> GetTasksByEmployeeIdAsync(int employeeId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTasksByEmployeeIdAsync));

            var tasks = await _employeeTaskRepository.GetByEmployeeIdAsync(employeeId);
            var result = tasks.Select(_employeeTaskMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetTasksByEmployeeIdAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTasksByEmployeeIdAsync));
            throw;
        }
    }

    public async Task<List<EmployeeTaskDto>> GetTasksByStatusAsync(TaskStatus status)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTasksByStatusAsync));

            var tasks = await _employeeTaskRepository.GetByStatusAsync(status);
            var result = tasks.Select(_employeeTaskMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetTasksByStatusAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTasksByStatusAsync));
            throw;
        }
    }

    public async Task<List<EmployeeTaskDto>> GetTasksByTaskTemplateIdAsync(int taskTemplateId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTasksByTaskTemplateIdAsync));

            var tasks = await _employeeTaskRepository.GetByTaskTemplateIdAsync(taskTemplateId);
            var result = tasks.Select(_employeeTaskMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetTasksByTaskTemplateIdAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTasksByTaskTemplateIdAsync));
            throw;
        }
    }

    public async Task<List<EmployeeTaskDto>> GetAllEmployeeTasksAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllEmployeeTasksAsync));

            var tasks = await _employeeTaskRepository.GetAllAsync();
            var result = tasks.Select(_employeeTaskMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllEmployeeTasksAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllEmployeeTasksAsync));
            throw;
        }
    }

    public async Task<List<EmployeeTaskDto>> GetOverdueTasksAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetOverdueTasksAsync));

            var tasks = await _employeeTaskRepository.GetOverdueTasksAsync();
            var result = tasks.Select(_employeeTaskMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetOverdueTasksAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetOverdueTasksAsync));
            throw;
        }
    }

    public async Task<SearchResultDto<EmployeeTaskDto>> SearchEmployeeTasksAsync(EmployeeTaskSearchDto searchDto, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(SearchEmployeeTasksAsync));

            var allTasks = await _employeeTaskRepository.GetAllAsync();
            var query = allTasks.AsQueryable();

            if (currentUserRole == "Employee" && currentUserId != null)
            {
                query = query.Where(t => t.UserId.ToString() == currentUserId);
            }

            if (searchDto.EmployeeId.HasValue)
            {
                query = query.Where(t => t.UserId == searchDto.EmployeeId.Value);
            }

            if (searchDto.Status.HasValue)
            {
                query = query.Where(t => t.Status == searchDto.Status.Value);
            }

            if (searchDto.TaskTemplateId.HasValue)
            {
                query = query.Where(t => t.TaskTemplateId == searchDto.TaskTemplateId.Value);
            }

            if (searchDto.DueDateFrom.HasValue)
            {
                query = query.Where(t => t.DueDate >= searchDto.DueDateFrom.Value);
            }

            if (searchDto.DueDateTo.HasValue)
            {
                query = query.Where(t => t.DueDate <= searchDto.DueDateTo.Value);
            }

            if (searchDto.OverdueOnly == true)
            {
                query = query.Where(t => t.DueDate < DateTime.UtcNow && t.Status != TaskStatus.Completed && t.Status != TaskStatus.Canceled);
            }

            if (!string.IsNullOrEmpty(searchDto.SearchTerm))
            {
                var searchTerm = searchDto.SearchTerm.ToLowerInvariant();
                query = query.Where(t => 
                    t.Title.ToLower().Contains(searchTerm) ||
                    (t.Description != null && t.Description.ToLower().Contains(searchTerm)));
            }

            query = searchDto.SortBy?.ToLowerInvariant() switch
            {
                "title" => searchDto.SortOrder == "asc" ? query.OrderBy(t => t.Title) : query.OrderByDescending(t => t.Title),
                "status" => searchDto.SortOrder == "asc" ? query.OrderBy(t => t.Status) : query.OrderByDescending(t => t.Status),
                "createdat" => searchDto.SortOrder == "asc" ? query.OrderBy(t => t.CreatedAt) : query.OrderByDescending(t => t.CreatedAt),
                "completedat" => searchDto.SortOrder == "asc" ? query.OrderBy(t => t.CompletedAt) : query.OrderByDescending(t => t.CompletedAt),
                _ => searchDto.SortOrder == "asc" ? query.OrderBy(t => t.DueDate) : query.OrderByDescending(t => t.DueDate)
            };

            var totalCount = query.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)searchDto.PageSize);

            var tasks = query
                .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToList();

            var result = new SearchResultDto<EmployeeTaskDto>
            {
                Data = tasks.Select(_employeeTaskMapping.MapToDto).ToList(),
                TotalCount = totalCount,
                PageNumber = searchDto.PageNumber,
                PageSize = searchDto.PageSize,
                TotalPages = totalPages,
                HasPreviousPage = searchDto.PageNumber > 1,
                HasNextPage = searchDto.PageNumber < totalPages
            };

            _logger.LogInformation("End: {MethodName}", nameof(SearchEmployeeTasksAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(SearchEmployeeTasksAsync));
            throw;
        }
    }

    public async Task<EmployeeTaskDto> CompleteTaskAsync(int id, string? notes = null, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(CompleteTaskAsync), id);

            var task = await _employeeTaskRepository.GetByIdAsync(id);
            if (task == null)
            {
                throw new KeyNotFoundException($"EmployeeTask with id {id} not found.");
            }

            if (currentUserRole == "Employee" && task.UserId.ToString() != currentUserId)
            {
                throw new UnauthorizedAccessException("You are not allowed to complete this task.");
            }

            if (task.Status == TaskStatus.Completed)
            {
                throw new InvalidOperationException("Task is already completed.");
            }

            if (task.TaskTemplate?.RequiresDocument == true)
            {
                var documents = await _documentRepository.GetCurrentDocumentsByTaskIdAsync(id);
                if (!documents.Any())
                {
                    throw new InvalidOperationException("Cannot complete task: Required documents are missing.");
                }
            }

            task.Status = TaskStatus.Completed;
            task.CompletedAt = DateTime.UtcNow;
            task.UpdatedAt = DateTime.UtcNow;
            task.UpdatedBy = currentUserId != null ? int.Parse(currentUserId) : null;

            var updated = await _employeeTaskRepository.UpdateAsync(task);
            var result = _employeeTaskMapping.MapToDto(updated);

            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(CompleteTaskAsync), id);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(CompleteTaskAsync), id);
            throw;
        }
    }

    public async Task<EmployeeTaskDto> ReopenTaskAsync(int id, string? reason = null, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(ReopenTaskAsync), id);

            if (currentUserRole != "HR" && currentUserRole != "Admin")
            {
                throw new UnauthorizedAccessException("Only HR and Admin can reopen tasks.");
            }

            var task = await _employeeTaskRepository.GetByIdAsync(id);
            if (task == null)
            {
                throw new KeyNotFoundException($"EmployeeTask with id {id} not found.");
            }

            if (task.Status != TaskStatus.Completed && task.Status != TaskStatus.Canceled)
            {
                throw new InvalidOperationException("Only completed or canceled tasks can be reopened.");
            }

            task.Status = TaskStatus.Pending;
            task.CompletedAt = null;
            task.UpdatedAt = DateTime.UtcNow;
            task.UpdatedBy = currentUserId != null ? int.Parse(currentUserId) : null;

            var updated = await _employeeTaskRepository.UpdateAsync(task);
            var result = _employeeTaskMapping.MapToDto(updated);

            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(ReopenTaskAsync), id);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(ReopenTaskAsync), id);
            throw;
        }
    }

}


using OnboardingSystem.Application.DTOs.EmployeeTasks;
using OnboardingSystem.Application.DTOs.Search;
using OnboardingSystem.Domain.Enums;
using TaskStatus = OnboardingSystem.Domain.Enums.TaskStatus;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface IEmployeeTaskService
{
    Task<EmployeeTaskDto> CreateEmployeeTaskAsync(CreateEmployeeTaskDto createDto);
    Task<EmployeeTaskDto> UpdateEmployeeTaskAsync(int id, UpdateEmployeeTaskDto updateDto);
    Task<bool> DeleteEmployeeTaskAsync(int id);
    Task<EmployeeTaskDto?> GetEmployeeTaskByIdAsync(int id);
    Task<List<EmployeeTaskDto>> GetTasksByEmployeeIdAsync(int employeeId);
    Task<List<EmployeeTaskDto>> GetTasksByStatusAsync(TaskStatus status);
    Task<List<EmployeeTaskDto>> GetTasksByTaskTemplateIdAsync(int taskTemplateId);
    Task<List<EmployeeTaskDto>> GetAllEmployeeTasksAsync();
    Task<List<EmployeeTaskDto>> GetOverdueTasksAsync();
    Task<SearchResultDto<EmployeeTaskDto>> SearchEmployeeTasksAsync(EmployeeTaskSearchDto searchDto, string? currentUserId = null, string? currentUserRole = null);
    Task<EmployeeTaskDto> CompleteTaskAsync(int id, string? notes = null, string? currentUserId = null, string? currentUserRole = null);
    Task<EmployeeTaskDto> ReopenTaskAsync(int id, string? reason = null, string? currentUserId = null, string? currentUserRole = null);
}


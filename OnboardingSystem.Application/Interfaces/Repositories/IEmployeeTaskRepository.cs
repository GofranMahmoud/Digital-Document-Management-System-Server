using OnboardingSystem.Domain.Entities.EmployeeTasks;
using OnboardingSystem.Domain.Enums;
using TaskStatus = OnboardingSystem.Domain.Enums.TaskStatus;

namespace OnboardingSystem.Application.Interfaces.Repositories;

public interface IEmployeeTaskRepository
{
    Task<EmployeeTask> AddAsync(EmployeeTask employeeTask);
    Task<EmployeeTask> UpdateAsync(EmployeeTask employeeTask);
    Task<bool> DeleteAsync(int id);
    Task<EmployeeTask?> GetByIdAsync(int id);
    Task<List<EmployeeTask>> GetByEmployeeIdAsync(int employeeId);
    Task<List<EmployeeTask>> GetByStatusAsync(TaskStatus status);
    Task<List<EmployeeTask>> GetByTaskTemplateIdAsync(int taskTemplateId);
    Task<List<EmployeeTask>> GetAllAsync();
    Task<List<EmployeeTask>> GetOverdueTasksAsync();
}


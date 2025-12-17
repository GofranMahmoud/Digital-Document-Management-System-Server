using OnboardingSystem.Domain.Entities.Departments;

namespace OnboardingSystem.Application.Interfaces.Repositories;

public interface IDepartmentRepository
{
    Task<Department> AddAsync(Department department);
    Task<Department> UpdateAsync(Department department);
    Task<bool> DeleteAsync(int id);
    Task<Department?> GetByIdAsync(int id);
    Task<Department?> GetByNameAsync(string name);
    Task<bool> NameExistsAsync(string name);
    Task<List<Department>> GetAllAsync();
    Task<List<Department>> GetActiveDepartmentsAsync();
}




using OnboardingSystem.Domain.Entities.Users;

namespace OnboardingSystem.Application.Interfaces.Repositories;

public interface IEmployeeRepository
{
    Task<User> AddAsync(User user);
    Task<User> UpdateAsync(User user);
    Task<bool> DeleteAsync(int id);
    Task<User?> GetByIdAsync(int id);
    Task<User?> GetByEmailAsync(string email);
    Task<bool> EmailExistsAsync(string email);
    Task<List<User>> GetAllAsync();
    Task<List<User>> GetByDepartmentIdAsync(int departmentId);
    Task<List<User>> GetByStatusAsync(OnboardingSystem.Domain.Enums.EmployeeStatus status);
    Task<bool> UserExistsAsync(int userId);
}




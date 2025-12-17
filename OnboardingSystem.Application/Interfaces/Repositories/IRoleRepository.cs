using OnboardingSystem.Domain.Entities.Roles;

namespace OnboardingSystem.Application.Interfaces.Repositories;

public interface IRoleRepository
{
    Task<Role> AddAsync(Role role);
    Task<Role> UpdateAsync(Role role);
    Task<bool> DeleteAsync(int id);
    Task<Role?> GetByIdAsync(int id);
    Task<Role?> GetByNameAsync(string name);
    Task<bool> NameExistsAsync(string name);
    Task<List<Role>> GetAllAsync();
}


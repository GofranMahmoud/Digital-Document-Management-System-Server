using OnboardingSystem.Application.DTOs.Search;
using OnboardingSystem.Application.DTOs.Users;
using OnboardingSystem.Domain.Entities.Users;
using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Application.Interfaces.Services
{
    public interface IUserService
    {
        Task<User> CreateUserAsync(User user);
        Task<User> UpdateUserAsync(User user);
        Task<bool> DeleteUserAsync(int id);
        Task<User?> GetUserByIdAsync(int id);
        Task<List<User>> GetAllUsersAsync();
        Task<List<User>> GetAllEmployeesAsync();
        Task<List<User>> GetUsersByDepartmentIdAsync(int departmentId);
        Task<List<User>> GetUsersByStatusAsync(EmployeeStatus status);
        Task<User?> GetUserByEmailAsync(string email);
        Task<bool> CheckIfUserExistsAsync(string email);
        Task<SearchResultDto<UserDto>> SearchUsersAsync(UserSearchDto searchDto);
      
    }
}

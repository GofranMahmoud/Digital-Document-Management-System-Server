using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Search;
using OnboardingSystem.Application.DTOs.Users;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Entities.Users;
using OnboardingSystem.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace OnboardingSystem.Application.Services
{
    public class UserService(IUserRepository _userRepository , ILogger<UserService> _logger) : IUserService
    {
        public async Task<User> CreateUserAsync(User user)
        {
            try
            {
                _logger.LogInformation("Start: {Method}", nameof(CreateUserAsync));
                _logger.LogInformation("Params: {User}", user);

                var result = await _userRepository.AddAsync(user);

                _logger.LogInformation("End: {Method}", nameof(CreateUserAsync));
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {Method}", nameof(CreateUserAsync));
                throw;
            }
        }

        public async Task<User?> GetUserByIdAsync(int id)
        {
            try
            {
                _logger.LogInformation("Start: {Method}", nameof(GetUserByIdAsync));
                _logger.LogInformation("Params: {Id}", id);

                var user = await _userRepository.GetByIdAsync(id);

                _logger.LogInformation("End: {Method}", nameof(GetUserByIdAsync));
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {Method}", nameof(GetUserByIdAsync));
                throw;
            }
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            try
            {
                _logger.LogInformation("Start: {Method}", nameof(GetAllUsersAsync));

                var users = await _userRepository.GetAllAsync();

                _logger.LogInformation("End: {Method}", nameof(GetAllUsersAsync));
                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {Method}", nameof(GetAllUsersAsync));
                throw;
            }
        }

        public async Task<List<User>> GetAllEmployeesAsync()
        {
            try
            {
                _logger.LogInformation("Start: {Method}", nameof(GetAllEmployeesAsync));

                var allUsers = await _userRepository.GetAllAsync();
                var employees = allUsers.Where(u => u.RoleId == 2).ToList();

                _logger.LogInformation("End: {Method}", nameof(GetAllEmployeesAsync));
                return employees;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {Method}", nameof(GetAllEmployeesAsync));
                throw;
            }
        }

        public async Task<List<User>> GetUsersByDepartmentIdAsync(int departmentId)
        {
            try
            {
                _logger.LogInformation("Start: {Method}", nameof(GetUsersByDepartmentIdAsync));

                var allUsers = await _userRepository.GetAllAsync();
                var users = allUsers
                    .Where(u => u.DepartmentId == departmentId)
                    .ToList();

                _logger.LogInformation("End: {Method}", nameof(GetUsersByDepartmentIdAsync));
                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {Method}", nameof(GetUsersByDepartmentIdAsync));
                throw;
            }
        }

        public async Task<List<User>> GetUsersByStatusAsync(EmployeeStatus status)
        {
            try
            {
                _logger.LogInformation("Start: {Method}", nameof(GetUsersByStatusAsync));

                var allUsers = await _userRepository.GetAllAsync();
                var users = allUsers
                    .Where(u => u.Status == status)
                    .ToList();

                _logger.LogInformation("End: {Method}", nameof(GetUsersByStatusAsync));
                return users;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {Method}", nameof(GetUsersByStatusAsync));
                throw;
            }
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            try
            {
                _logger.LogInformation("Start: {Method}", nameof(UpdateUserAsync));
                _logger.LogInformation("Params: {User}", user);

                var result = await _userRepository.UpdateAsync(user);

                _logger.LogInformation("End: {Method}", nameof(UpdateUserAsync));
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {Method}", nameof(UpdateUserAsync));
                throw;
            }
        }

        public async Task<bool> DeleteUserAsync(int id)
        {
            try
            {
                _logger.LogInformation("Start: {Method}", nameof(DeleteUserAsync));

                var user = await _userRepository.GetByIdAsync(id);
                if (user == null)
                {
                    _logger.LogWarning("User with id {Id} not found", id);
                    return false;
                }

                user.IsActive = false;
                user.Status = EmployeeStatus.Archived;
                user.UpdatedAt = DateTime.UtcNow;

                await _userRepository.UpdateAsync(user);

                _logger.LogInformation("End: {Method}", nameof(DeleteUserAsync));
                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {Method}", nameof(DeleteUserAsync));
                throw;
            }
        }

        public async Task<bool> CheckIfUserExistsAsync(string email)
        {
            try
            {
                _logger.LogInformation("Start: {Method}", nameof(CheckIfUserExistsAsync));
                _logger.LogInformation("Params: {Email}", email);

                var exists = await _userRepository.EmailExistsAsync(email);

                _logger.LogInformation("End: {Method}", nameof(CheckIfUserExistsAsync));
                return exists;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {Method}", nameof(CheckIfUserExistsAsync));
                throw;
            }
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            try
            {
                _logger.LogInformation("Start: {Method}", nameof(GetUserByEmailAsync));
                _logger.LogInformation("Params: {Email}", email);

                var user = await _userRepository.GetByEmailAsync(email);

                _logger.LogInformation("End: {Method}", nameof(GetUserByEmailAsync));
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in {Method}", nameof(GetUserByEmailAsync));
                throw;
            }
        }

        public async Task<SearchResultDto<UserDto>> SearchUsersAsync(UserSearchDto searchDto)
        {
            try
            {
                _logger.LogInformation("Start: {MethodName}", nameof(SearchUsersAsync));

                var allUsers = await _userRepository.GetAllAsync();
                var query = allUsers.AsQueryable();

                if (!string.IsNullOrEmpty(searchDto.SearchTerm))
                {
                    var searchTerm = searchDto.SearchTerm.ToLowerInvariant();
                    query = query.Where(u => 
                        u.FirstName.ToLower().Contains(searchTerm) ||
                        u.LastName.ToLower().Contains(searchTerm) ||
                        u.Email.ToLower().Contains(searchTerm));
                }

                if (searchDto.DepartmentId.HasValue)
                {
                    query = query.Where(u => u.DepartmentId == searchDto.DepartmentId.Value);
                }

                if (searchDto.Status.HasValue)
                {
                    query = query.Where(u => u.Status == searchDto.Status.Value);
                }

                if (searchDto.IsActive.HasValue)
                {
                    query = query.Where(u => u.IsActive == searchDto.IsActive.Value);
                }

                if (searchDto.RoleId.HasValue)
                {
                    query = query.Where(u => u.RoleId == searchDto.RoleId.Value);
                }

                if (searchDto.HireDateFrom.HasValue)
                {
                    query = query.Where(u => u.HireDate >= searchDto.HireDateFrom.Value);
                }

                if (searchDto.HireDateTo.HasValue)
                {
                    query = query.Where(u => u.HireDate <= searchDto.HireDateTo.Value);
                }

                query = searchDto.SortBy?.ToLowerInvariant() switch
                {
                    "firstname" => searchDto.SortOrder == "asc" ? query.OrderBy(u => u.FirstName) : query.OrderByDescending(u => u.FirstName),
                    "email" => searchDto.SortOrder == "asc" ? query.OrderBy(u => u.Email) : query.OrderByDescending(u => u.Email),
                    "hiredate" => searchDto.SortOrder == "asc" ? query.OrderBy(u => u.HireDate) : query.OrderByDescending(u => u.HireDate),
                    "createdat" => searchDto.SortOrder == "asc" ? query.OrderBy(u => u.CreatedAt) : query.OrderByDescending(u => u.CreatedAt),
                    _ => searchDto.SortOrder == "asc" ? query.OrderBy(u => u.LastName) : query.OrderByDescending(u => u.LastName)
                };

                var totalCount = query.Count();
                var totalPages = (int)Math.Ceiling(totalCount / (double)searchDto.PageSize);

                var userList = query
                    .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                    .Take(searchDto.PageSize)
                    .ToList();

                var userDtos = userList.Select(u => new UserDto
                {
                    Id = u.Id,
                    FirstName = u.FirstName,
                    SecondName = u.SecondName,
                    ThirdName = u.ThirdName,
                    LastName = u.LastName,
                    Email = u.Email,
                    PhoneNumber = u.PhoneNumber,
                    PhoneNumberConfirmed = u.PhoneNumberConfirmed,
                    EmailConfirmed = u.EmailConfirmed,
                    DisplayName = u.DisplayName,
                    HireDate = u.HireDate,
                    IsActive = u.IsActive,
                    DepartmentId = u.DepartmentId,
                    DepartmentName = u.Department?.Name,
                    RoleId = u.RoleId,
                    RoleName = u.Role?.Name,
                    Status = u.Status,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt,
                    LastLoginAt = u.LastLoginAt
                }).ToList();

                var result = new SearchResultDto<UserDto>
                {
                    Data = userDtos,
                    TotalCount = totalCount,
                    PageNumber = searchDto.PageNumber,
                    PageSize = searchDto.PageSize,
                    TotalPages = totalPages,
                    HasPreviousPage = searchDto.PageNumber > 1,
                    HasNextPage = searchDto.PageNumber < totalPages
                };

                _logger.LogInformation("End: {MethodName}", nameof(SearchUsersAsync));
                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error {MethodName}", nameof(SearchUsersAsync));
                throw;
            }
        }
    }
}

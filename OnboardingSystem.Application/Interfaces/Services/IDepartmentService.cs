using OnboardingSystem.Application.DTOs.Departments;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface IDepartmentService
{
    Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto createDto);
    Task<DepartmentDto> UpdateDepartmentAsync(int id, UpdateDepartmentDto updateDto);
    Task<bool> DeleteDepartmentAsync(int id);
    Task<DepartmentDto?> GetDepartmentByIdAsync(int id);
    Task<DepartmentDto?> GetDepartmentByNameAsync(string name);
    Task<List<DepartmentDto>> GetAllDepartmentsAsync();
    Task<List<DepartmentDto>> GetActiveDepartmentsAsync();
    Task<bool> CheckIfNameExistsAsync(string name);
}




using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Departments;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Entities.Departments;

namespace OnboardingSystem.Application.Services;

public class DepartmentService(IDepartmentRepository _departmentRepository ,
                               IDepartmentMapping _departmentMapping ,
                               ILogger<DepartmentService> _logger) : IDepartmentService
{
    public async Task<DepartmentDto> CreateDepartmentAsync(CreateDepartmentDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateDepartmentAsync));

            var nameExists = await _departmentRepository.NameExistsAsync(createDto.Name);
            if (nameExists)
            {
                _logger.LogWarning("Department name {Name} already exists", createDto.Name);
                throw new InvalidOperationException($"Department name {createDto.Name} already exists.");
            }

            var department = new Department
            {
                Name = createDto.Name,
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
            };

            var createdDepartment = await _departmentRepository.AddAsync(department);

            var result = _departmentMapping.MapToDto(createdDepartment);

            _logger.LogInformation("End: {MethodName}", nameof(CreateDepartmentAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateDepartmentAsync));
            throw;
        }
    }

    public async Task<DepartmentDto> UpdateDepartmentAsync(int id, UpdateDepartmentDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateDepartmentAsync));

            var department = await _departmentRepository.GetByIdAsync(id);
            if (department == null)
            {
                _logger.LogWarning("Department with id {Id} not found", id);
                throw new KeyNotFoundException($"Department with id {id} not found.");
            }

            if (department.Name.ToUpper() != updateDto.Name.ToUpper())
            {
                var nameExists = await _departmentRepository.NameExistsAsync(updateDto.Name);
                if (nameExists)
                {
                    _logger.LogWarning("Department name {Name} already exists", updateDto.Name);
                    throw new InvalidOperationException($"Department name {updateDto.Name} already exists.");
                }
            }

            department.Name = updateDto.Name;
            department.IsActive = updateDto.IsActive;
            department.UpdatedAt = DateTime.UtcNow;

            var updatedDepartment = await _departmentRepository.UpdateAsync(department);

            var result = _departmentMapping.MapToDto(updatedDepartment);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateDepartmentAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateDepartmentAsync));
            throw;
        }
    }

    public async Task<bool> DeleteDepartmentAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteDepartmentAsync));

            var department = await _departmentRepository.GetByIdAsync(id);
            if (department != null && department.Employees.Any())
            {
                _logger.LogWarning("Cannot delete department {Id} because it has employees", id);
                throw new InvalidOperationException($"Cannot delete department because it has {department.Employees.Count} employee(s).");
            }

            var result = await _departmentRepository.DeleteAsync(id);

            _logger.LogInformation("End: {MethodName}", nameof(DeleteDepartmentAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteDepartmentAsync));
            throw;
        }
    }

    public async Task<DepartmentDto?> GetDepartmentByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetDepartmentByIdAsync));

            var department = await _departmentRepository.GetByIdAsync(id);
            if (department == null)
            {
                _logger.LogInformation("End: {MethodName} - Department not found", nameof(GetDepartmentByIdAsync));
                return null;
            }

            var result = _departmentMapping.MapToDto(department);

            _logger.LogInformation("End: {MethodName}", nameof(GetDepartmentByIdAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetDepartmentByIdAsync));
            throw;
        }
    }

    public async Task<DepartmentDto?> GetDepartmentByNameAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetDepartmentByNameAsync));

            var department = await _departmentRepository.GetByNameAsync(name);
            if (department == null)
            {
                _logger.LogInformation("End: {MethodName} - Department not found", nameof(GetDepartmentByNameAsync));
                return null;
            }

            var result = _departmentMapping.MapToDto(department);

            _logger.LogInformation("End: {MethodName}", nameof(GetDepartmentByNameAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetDepartmentByNameAsync));
            throw;
        }
    }

    public async Task<List<DepartmentDto>> GetAllDepartmentsAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllDepartmentsAsync));

            var departments = await _departmentRepository.GetAllAsync();
            var result = departments.Select(_departmentMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllDepartmentsAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllDepartmentsAsync));
            throw;
        }
    }

    public async Task<List<DepartmentDto>> GetActiveDepartmentsAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetActiveDepartmentsAsync));

            var departments = await _departmentRepository.GetActiveDepartmentsAsync();
            var result = departments.Select(_departmentMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetActiveDepartmentsAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetActiveDepartmentsAsync));
            throw;
        }
    }

    public async Task<bool> CheckIfNameExistsAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CheckIfNameExistsAsync));

            var exists = await _departmentRepository.NameExistsAsync(name);

            _logger.LogInformation("End: {MethodName}", nameof(CheckIfNameExistsAsync));
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CheckIfNameExistsAsync));
            throw;
        }
    }

}




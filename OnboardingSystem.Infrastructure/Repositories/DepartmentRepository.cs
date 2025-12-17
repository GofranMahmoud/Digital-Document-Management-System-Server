using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.Interfaces.Data;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Domain.Entities.Departments;

namespace OnboardingSystem.Infrastructure.Repositories;

public class DepartmentRepository (IOnboardingDbContext _context ,
                                   ILogger<DepartmentRepository> _logger) : IDepartmentRepository
{
    public async Task<Department> AddAsync(Department department)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(AddAsync));

            await _context.Departments.AddAsync(department);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(AddAsync));
            return department;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(AddAsync));
            throw;
        }
    }

    public async Task<Department> UpdateAsync(Department department)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateAsync));

            _context.Departments.Update(department);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(UpdateAsync));
            return department;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateAsync));
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteAsync));

            var department = await _context.Departments.FindAsync(id);
            if (department == null)
            {
                _logger.LogWarning("Department with id {Id} not found", id);
                return false;
            }

            _context.Departments.Remove(department);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(DeleteAsync));
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteAsync));
            throw;
        }
    }

    public async Task<Department?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByIdAsync));

            var department = await _context.Departments
                .Include(d => d.Employees)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            _logger.LogInformation("End: {MethodName}", nameof(GetByIdAsync));
            return department;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByIdAsync));
            throw;
        }
    }

    public async Task<Department?> GetByNameAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByNameAsync));

            var department = await _context.Departments
                .Include(d => d.Employees)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name.ToUpper() == name.ToUpper());

            _logger.LogInformation("End: {MethodName}", nameof(GetByNameAsync));
            return department;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByNameAsync));
            throw;
        }
    }

    public async Task<bool> NameExistsAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(NameExistsAsync));

            var exists = await _context.Departments
                .AsNoTracking()
                .AnyAsync(x => x.Name.ToUpper() == name.ToUpper());

            _logger.LogInformation("End: {MethodName}", nameof(NameExistsAsync));
            return exists;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(NameExistsAsync));
            throw;
        }
    }

    public async Task<List<Department>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllAsync));

            var departments = await _context.Departments
                .Include(d => d.Employees)
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllAsync));
            return departments;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllAsync));
            throw;
        }
    }

    public async Task<List<Department>> GetActiveDepartmentsAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetActiveDepartmentsAsync));

            var departments = await _context.Departments
                .Include(d => d.Employees)
                .AsNoTracking()
                .Where(x => x.IsActive)
                .OrderBy(x => x.Name)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetActiveDepartmentsAsync));
            return departments;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetActiveDepartmentsAsync));
            throw;
        }
    }
}




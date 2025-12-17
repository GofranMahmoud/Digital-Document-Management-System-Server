using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.Interfaces.Data;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Domain.Entities.Roles;

namespace OnboardingSystem.Infrastructure.Repositories;

public class RoleRepository (IOnboardingDbContext _context ,
                             ILogger<RoleRepository> _logger): IRoleRepository
{
   
    public async Task<Role> AddAsync(Role role)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(AddAsync));

            await _context.Roles.AddAsync(role);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(AddAsync));
            return role;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(AddAsync));
            throw;
        }
    }

    public async Task<Role> UpdateAsync(Role role)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateAsync));

            _context.Roles.Update(role);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(UpdateAsync));
            return role;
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

            var role = await _context.Roles.FindAsync(id);
            if (role == null)
            {
                _logger.LogWarning("Role with id {Id} not found", id);
                return false;
            }

            _context.Roles.Remove(role);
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

    public async Task<Role?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByIdAsync));

            var role = await _context.Roles
                .Include(r => r.Users)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            _logger.LogInformation("End: {MethodName}", nameof(GetByIdAsync));
            return role;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByIdAsync));
            throw;
        }
    }

    public async Task<Role?> GetByNameAsync(string name)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByNameAsync));

            var role = await _context.Roles
                .Include(r => r.Users)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Name.ToUpper() == name.ToUpper());

            _logger.LogInformation("End: {MethodName}", nameof(GetByNameAsync));
            return role;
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

            var exists = await _context.Roles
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

    public async Task<List<Role>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllAsync));

            var roles = await _context.Roles
                .Include(r => r.Users)
                .AsNoTracking()
                .OrderBy(x => x.Name)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllAsync));
            return roles;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllAsync));
            throw;
        }
    }
}


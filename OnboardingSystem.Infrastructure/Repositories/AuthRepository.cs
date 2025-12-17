using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.Interfaces.Data;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Domain.Entities.Users;

namespace OnboardingSystem.Infrastructure.Repositories;

public class AuthRepository( IOnboardingDbContext _context,
                             ILogger<AuthRepository> _logger) : IAuthRepository
{
    public async Task<User?> GetUserByEmailAsync(string email)
    {
        try
        {
            _logger.LogInformation("Getting user by email: {Email}", email);

            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(x => x.Email.ToUpper() == email.ToUpper());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by email {Email}", email);
            throw;
        }
    }

    public async Task<User?> GetUserByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Getting user by id: {Id}", id);

            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(x => x.Id == id);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user by id {Id}", id);
            throw;
        }
    }

    public async Task<bool> EmailExistsAsync(string email)
    {
        try
        {
            _logger.LogInformation("Checking if email exists: {Email}", email);

            return await _context.Users
                .AsNoTracking()
                .AnyAsync(x => x.Email.ToUpper() == email.ToUpper());
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking if email exists: {Email}", email);
            throw;
        }
    }

    public async Task<User> CreateUserAsync(User user)
    {
        try
        {
            _logger.LogInformation("Creating user: {@User}", user);

            await _context.Users.AddAsync(user);
            await _context.SaveChangesAsync();

            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == user.Id) ?? user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user");
            throw;
        }
    }

    public async Task<User> UpdateUserAsync(User user)
    {
        try
        {
            _logger.LogInformation("Updating user: {@User}", user);

            _context.Users.Update(user);
            await _context.SaveChangesAsync();

            return await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Id == user.Id) ?? user;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating user");
            throw;
        }
    }
}


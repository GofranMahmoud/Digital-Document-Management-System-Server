using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.Interfaces.Data;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Domain.Entities.Users;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnboardingSystem.Infrastructure.Repositories
{
    public class UserRepository(IOnboardingDbContext _context, 
                                ILogger<UserRepository> _logger) : IUserRepository
    {
        public async Task<User> AddAsync(User user)
        {
            try
            {
                _logger.LogInformation("Adding user: {@user}", user);

                await _context.Users.AddAsync(user);
                await _context.SaveChangesAsync();

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while adding user");
                throw;
            }
        }

        public async Task<User> UpdateAsync(User user)
        {
            try
            {
                _context.Users.Update(user);
                await _context.SaveChangesAsync();

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while updating user");
                throw;
            }
        }

        public async Task<User?> GetByIdAsync(int id)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Role)
                    .Include(u => u.Department)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Id == id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by id {id}", id);
                throw;
            }
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Role)
                    .AsNoTracking()
                    .FirstOrDefaultAsync(x => x.Email.ToUpper() == email.ToUpper());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by email {email}", email);
                throw;
            }
        }

        public async Task<bool> EmailExistsAsync(string email)
        {
            try
            {
                return await _context.Users
                    .AsNoTracking()
                    .AnyAsync(x => x.Email.ToUpper() == email.ToUpper());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking existing email");
                throw;
            }
        }

        public async Task<List<User>> GetAllAsync()
        {
            try
            {
                return await _context.Users
                    .Include(u => u.Role)
                    .Include(u => u.Department)
                    .AsNoTracking()
                    .OrderBy(x => x.Id)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting all users");
                throw;
            }
        }
    }
}


using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.Interfaces.Data;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Domain.Entities.Notifications;
using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Infrastructure.Repositories;

public class NotificationRepository (IOnboardingDbContext _context,
                                     ILogger<NotificationRepository> _logger) : INotificationRepository
{
   
    public async Task<Notification> AddAsync(Notification notification)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(AddAsync));

            await _context.Notifications.AddAsync(notification);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(AddAsync));
            return notification;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(AddAsync));
            throw;
        }
    }

    public async Task<Notification> UpdateAsync(Notification notification)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateAsync));

            _context.Notifications.Update(notification);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(UpdateAsync));
            return notification;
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

            var notification = await _context.Notifications.FindAsync(id);
            if (notification == null)
            {
                _logger.LogWarning("Notification with id {Id} not found", id);
                return false;
            }

            _context.Notifications.Remove(notification);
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

    public async Task<Notification?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByIdAsync));

            var notification = await _context.Notifications
                .Include(n => n.RecipientUser)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            _logger.LogInformation("End: {MethodName}", nameof(GetByIdAsync));
            return notification;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByIdAsync));
            throw;
        }
    }

    public async Task<List<Notification>> GetByRecipientUserIdAsync(int recipientUserId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByRecipientUserIdAsync));

            var notifications = await _context.Notifications
                .Include(n => n.RecipientUser)
                .AsNoTracking()
                .Where(x => x.RecipientUserId == recipientUserId)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetByRecipientUserIdAsync));
            return notifications;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByRecipientUserIdAsync));
            throw;
        }
    }

    public async Task<List<Notification>> GetUnreadByRecipientUserIdAsync(int recipientUserId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetUnreadByRecipientUserIdAsync));

            var notifications = await _context.Notifications
                .Include(n => n.RecipientUser)
                .AsNoTracking()
                .Where(x => x.RecipientUserId == recipientUserId && !x.IsRead)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetUnreadByRecipientUserIdAsync));
            return notifications;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetUnreadByRecipientUserIdAsync));
            throw;
        }
    }

    public async Task<List<Notification>> GetByTypeAsync(NotificationType type)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByTypeAsync));

            var notifications = await _context.Notifications
                .Include(n => n.RecipientUser)
                .AsNoTracking()
                .Where(x => x.Type == type)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetByTypeAsync));
            return notifications;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByTypeAsync));
            throw;
        }
    }

    public async Task<List<Notification>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllAsync));

            var notifications = await _context.Notifications
                .Include(n => n.RecipientUser)
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllAsync));
            return notifications;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllAsync));
            throw;
        }
    }
}


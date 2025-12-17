using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Notifications;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Entities.Notifications;

namespace OnboardingSystem.Application.Services;

public class NotificationService (INotificationRepository _notificationRepository,
                                  IUserRepository _userRepository,
                                  INotificationMapping _notificationMapping,
                                  ILogger<NotificationService> _logger): INotificationService
{
    
    public async Task<NotificationDto> CreateNotificationAsync(CreateNotificationDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateNotificationAsync));

            var user = await _userRepository.GetByIdAsync(createDto.RecipientUserId);
            if (user == null)
            {
                _logger.LogWarning("User with id {Id} not found", createDto.RecipientUserId);
                throw new KeyNotFoundException($"User with id {createDto.RecipientUserId} not found.");
            }

            var notification = new Notification
            {
                RecipientUserId = createDto.RecipientUserId,
                EmployeeTaskId = createDto.EmployeeTaskId,
                Type = createDto.Type,
                Title = createDto.Title,
                Message = createDto.Message,
                MetadataJson = createDto.MetadataJson,
                IsRead = false,
                CreatedAt = DateTime.UtcNow,
            };

            var createdNotification = await _notificationRepository.AddAsync(notification);

            var result = _notificationMapping.MapToDto(createdNotification);

            _logger.LogInformation("End: {MethodName}", nameof(CreateNotificationAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateNotificationAsync));
            throw;
        }
    }

    public async Task<NotificationDto> UpdateNotificationAsync(int id, UpdateNotificationDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateNotificationAsync));

            var notification = await _notificationRepository.GetByIdAsync(id);
            if (notification == null)
            {
                _logger.LogWarning("Notification with id {Id} not found", id);
                throw new KeyNotFoundException($"Notification with id {id} not found.");
            }

            notification.IsRead = updateDto.IsRead;
            if (updateDto.IsRead && !notification.ReadAt.HasValue)
            {
                notification.ReadAt = DateTime.UtcNow;
            }
            else if (!updateDto.IsRead)
            {
                notification.ReadAt = null;
            }

            notification.UpdatedAt = DateTime.UtcNow;

            var updatedNotification = await _notificationRepository.UpdateAsync(notification);

            var result = _notificationMapping.MapToDto(updatedNotification);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateNotificationAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateNotificationAsync));
            throw;
        }
    }

    public async Task<bool> DeleteNotificationAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteNotificationAsync));

            var result = await _notificationRepository.DeleteAsync(id);

            _logger.LogInformation("End: {MethodName}", nameof(DeleteNotificationAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteNotificationAsync));
            throw;
        }
    }

    public async Task<NotificationDto?> GetNotificationByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetNotificationByIdAsync));

            var notification = await _notificationRepository.GetByIdAsync(id);
            if (notification == null)
            {
                _logger.LogInformation("End: {MethodName} - Notification not found", nameof(GetNotificationByIdAsync));
                return null;
            }

            var result = _notificationMapping.MapToDto(notification);

            _logger.LogInformation("End: {MethodName}", nameof(GetNotificationByIdAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetNotificationByIdAsync));
            throw;
        }
    }

    public async Task<List<NotificationDto>> GetNotificationsByRecipientUserIdAsync(int recipientUserId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetNotificationsByRecipientUserIdAsync));

            var notifications = await _notificationRepository.GetByRecipientUserIdAsync(recipientUserId);
            var result = notifications.Select(_notificationMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetNotificationsByRecipientUserIdAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetNotificationsByRecipientUserIdAsync));
            throw;
        }
    }

    public async Task<List<NotificationDto>> GetUnreadNotificationsByRecipientUserIdAsync(int recipientUserId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetUnreadNotificationsByRecipientUserIdAsync));

            var notifications = await _notificationRepository.GetUnreadByRecipientUserIdAsync(recipientUserId);
            var result = notifications.Select(_notificationMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetUnreadNotificationsByRecipientUserIdAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetUnreadNotificationsByRecipientUserIdAsync));
            throw;
        }
    }

    public async Task<List<NotificationDto>> GetNotificationsByTypeAsync(OnboardingSystem.Domain.Enums.NotificationType type)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetNotificationsByTypeAsync));

            var notifications = await _notificationRepository.GetByTypeAsync(type);
            var result = notifications.Select(_notificationMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetNotificationsByTypeAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetNotificationsByTypeAsync));
            throw;
        }
    }

    public async Task<List<NotificationDto>> GetAllNotificationsAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllNotificationsAsync));

            var notifications = await _notificationRepository.GetAllAsync();
            var result = notifications.Select(_notificationMapping.MapToDto).ToList();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllNotificationsAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllNotificationsAsync));
            throw;
        }
    }

    public async Task MarkAsReadAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(MarkAsReadAsync));

            var notification = await _notificationRepository.GetByIdAsync(id);
            if (notification == null)
            {
                _logger.LogWarning("Notification with id {Id} not found", id);
                throw new KeyNotFoundException($"Notification with id {id} not found.");
            }

            notification.IsRead = true;
            if (!notification.ReadAt.HasValue)
            {
                notification.ReadAt = DateTime.UtcNow;
            }

            await _notificationRepository.UpdateAsync(notification);

            _logger.LogInformation("End: {MethodName}", nameof(MarkAsReadAsync));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(MarkAsReadAsync));
            throw;
        }
    }

}


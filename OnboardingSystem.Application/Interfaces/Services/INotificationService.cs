using OnboardingSystem.Application.DTOs.Notifications;
using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface INotificationService
{
    Task<NotificationDto> CreateNotificationAsync(CreateNotificationDto createDto);
    Task<NotificationDto> UpdateNotificationAsync(int id, UpdateNotificationDto updateDto);
    Task<bool> DeleteNotificationAsync(int id);
    Task<NotificationDto?> GetNotificationByIdAsync(int id);
    Task<List<NotificationDto>> GetNotificationsByRecipientUserIdAsync(int recipientUserId);
    Task<List<NotificationDto>> GetUnreadNotificationsByRecipientUserIdAsync(int recipientUserId);
    Task<List<NotificationDto>> GetNotificationsByTypeAsync(NotificationType type);
    Task<List<NotificationDto>> GetAllNotificationsAsync();
    Task MarkAsReadAsync(int id);
}


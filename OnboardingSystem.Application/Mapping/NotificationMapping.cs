using OnboardingSystem.Application.DTOs.Notifications;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Domain.Entities.Notifications;

namespace OnboardingSystem.Application.Mapping;

public class NotificationMapping : INotificationMapping
{
    public NotificationDto MapToDto(Notification notification)
    {
        return new NotificationDto
        {
            Id = notification.Id,
            RecipientUserId = notification.RecipientUserId,
            RecipientUserName = notification.RecipientUser?.DisplayName ?? string.Empty,
            Type = notification.Type,
            Title = notification.Title,
            Message = notification.Message,
            SentAt = notification.SentAt,
            IsRead = notification.IsRead,
            ReadAt = notification.ReadAt,
            CreatedAt = notification.CreatedAt,
            MetadataJson = notification.MetadataJson
        };
    }
}


using OnboardingSystem.Application.DTOs.Notifications;
using OnboardingSystem.Domain.Entities.Notifications;

namespace OnboardingSystem.Application.Interfaces.Mapping;

public interface INotificationMapping
{
    NotificationDto MapToDto(Notification notification);
}


using OnboardingSystem.Domain.Entities.Notifications;
using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Application.Interfaces.Repositories;

public interface INotificationRepository
{
    Task<Notification> AddAsync(Notification notification);
    Task<Notification> UpdateAsync(Notification notification);
    Task<bool> DeleteAsync(int id);
    Task<Notification?> GetByIdAsync(int id);
    Task<List<Notification>> GetByRecipientUserIdAsync(int recipientUserId);
    Task<List<Notification>> GetUnreadByRecipientUserIdAsync(int recipientUserId);
    Task<List<Notification>> GetByTypeAsync(NotificationType type);
    Task<List<Notification>> GetAllAsync();
}


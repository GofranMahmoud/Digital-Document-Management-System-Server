using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Application.DTOs.Notifications;

public class NotificationDto
{
    public int Id { get; set; }
    public int RecipientUserId { get; set; }
    public string RecipientUserName { get; set; } = string.Empty;
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public DateTime? SentAt { get; set; }
    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime? CreatedAt { get; set; }
    public string? MetadataJson { get; set; }
}


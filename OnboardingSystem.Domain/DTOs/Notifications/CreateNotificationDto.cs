using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Application.DTOs.Notifications;

public class CreateNotificationDto
{
    public int RecipientUserId { get; set; }
    public NotificationType Type { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;
    public string? MetadataJson { get; set; }
    public int? EmployeeTaskId { get; set; }
}


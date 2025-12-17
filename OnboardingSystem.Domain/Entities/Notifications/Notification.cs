using OnboardingSystem.Domain.Entities.EmployeeTasks;
using OnboardingSystem.Domain.Entities.Users;
using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Domain.Entities.Notifications;

public class Notification
{
    public int Id { get; set; }

    public int RecipientUserId { get; set; }
    public User RecipientUser { get; set; } = null!;

    public NotificationType Type { get; set; }

    public string Title { get; set; } = string.Empty;
    public string Message { get; set; } = string.Empty;

    public DateTime? SentAt { get; set; }

    public bool IsRead { get; set; }
    public DateTime? ReadAt { get; set; }
    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public string? MetadataJson { get; set; }

    public int? EmployeeTaskId { get; set; }
    public EmployeeTask? EmployeeTask { get; set; }
}


 
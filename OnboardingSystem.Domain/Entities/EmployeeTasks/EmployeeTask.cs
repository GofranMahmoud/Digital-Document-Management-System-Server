using OnboardingSystem.Domain.Entities.Documents;
using OnboardingSystem.Domain.Entities.TaskTemplates;
using OnboardingSystem.Domain.Entities.Users;
using OnboardingSystem.Domain.Enums;
using System.ComponentModel.DataAnnotations;
using TaskStatus = OnboardingSystem.Domain.Enums.TaskStatus;

namespace OnboardingSystem.Domain.Entities.EmployeeTasks;

public class EmployeeTask
{
    public int Id { get; set; }

    public int UserId { get; set; }
    public User User { get; set; } = null!;

    public int? TaskTemplateId { get; set; }
    public TaskTemplate? TaskTemplate { get; set; } 

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }

    public TaskStatus Status { get; set; } = TaskStatus.Pending;

    public DateTime? DueDate { get; set; }
    public DateTime? CompletedAt { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ICollection<Document> Documents { get; set; } = new List<Document>();
}


 
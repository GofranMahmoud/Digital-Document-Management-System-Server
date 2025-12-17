namespace OnboardingSystem.Application.DTOs.TaskTemplates;

public class TaskTemplateDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool RequiresDocument { get; set; }
    public bool IsActive { get; set; }
    public int? DefaultDueDays { get; set; }
    public int TaskCount { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}


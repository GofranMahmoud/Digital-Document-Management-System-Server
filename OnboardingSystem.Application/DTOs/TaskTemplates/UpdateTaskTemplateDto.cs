namespace OnboardingSystem.Application.DTOs.TaskTemplates;

public class UpdateTaskTemplateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool RequiresDocument { get; set; }
    public bool IsActive { get; set; }
    public int? DefaultDueDays { get; set; }
}


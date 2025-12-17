namespace OnboardingSystem.Application.DTOs.TaskTemplates;

public class CreateTaskTemplateDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool RequiresDocument { get; set; } = true;
    public int? DefaultDueDays { get; set; }
}


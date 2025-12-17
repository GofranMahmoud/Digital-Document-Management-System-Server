using OnboardingSystem.Domain.Entities.EmployeeTasks;

namespace OnboardingSystem.Domain.Entities.TaskTemplates;

public class TaskTemplate
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }

    public bool RequiresDocument { get; set; } = true;
    public bool IsActive { get; set; } = true;

    public int? DefaultDueDays { get; set; }

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ICollection<EmployeeTask> EmployeeTasks { get; set; } = new List<EmployeeTask>();
}

 
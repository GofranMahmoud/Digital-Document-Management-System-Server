using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Application.DTOs.EmployeeTasks;

public class CreateEmployeeTaskDto
{
    public int EmployeeId { get; set; }
    public int TaskTemplateId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public DateTime? DueDate { get; set; }
}


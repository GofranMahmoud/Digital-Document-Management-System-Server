using OnboardingSystem.Application.DTOs.EmployeeTasks;

namespace OnboardingSystem.Application.DTOs.Reporting;

public class EmployeeOnboardingReportDto
{
    public int EmployeeId { get; set; }
    public string EmployeeName { get; set; } = string.Empty;
    public DateOnly HireDate { get; set; }
    public string OnboardingStatus { get; set; } = string.Empty;
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
    public int OverdueTasks { get; set; }
    public double CompletionPercentage { get; set; }
    public List<EmployeeTaskDto> Tasks { get; set; } = new();
    public int DocumentsCount { get; set; }
    public int DaysSinceHire { get; set; }
    public DateOnly? EstimatedCompletionDate { get; set; }
}


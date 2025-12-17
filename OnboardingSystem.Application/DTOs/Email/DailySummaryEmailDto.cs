namespace OnboardingSystem.Application.DTOs.Email;

public class DailySummaryEmailDto
{
    public int EmployeeId { get; set; }
    public bool SendToEmployee { get; set; } = true;
    public bool SendToHR { get; set; } = true;
    public bool IncludeCompletedTasks { get; set; } = true;
    public bool IncludePendingTasks { get; set; } = true;
    public bool IncludeOverdueTasks { get; set; } = true;
}


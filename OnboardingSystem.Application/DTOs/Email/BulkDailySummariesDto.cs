namespace OnboardingSystem.Application.DTOs.Email;

public class BulkDailySummariesDto
{
    public bool SendToEmployees { get; set; } = true;
    public bool SendToHR { get; set; } = true;
    public bool IncludeCompletedTasks { get; set; } = true;
    public bool IncludePendingTasks { get; set; } = true;
    public bool IncludeOverdueTasks { get; set; } = true;
    public int? DepartmentId { get; set; }
}


namespace OnboardingSystem.Application.DTOs.Reporting;

public class DashboardStatisticsDto
{
    public int TotalEmployees { get; set; }
    public int ActiveEmployees { get; set; }
    public int OnboardingEmployees { get; set; }
    public int TotalTasks { get; set; }
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
    public int OverdueTasks { get; set; }
    public int TotalDocuments { get; set; }
    public int DepartmentsCount { get; set; }
    public int TasksCompletedThisMonth { get; set; }
    public int TasksCompletedLastMonth { get; set; }
}


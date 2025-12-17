namespace OnboardingSystem.Application.DTOs.Reporting;

public class CompletedVsPendingDto
{
    public int CompletedTasks { get; set; }
    public int PendingTasks { get; set; }
    public int InProgressTasks { get; set; }
    public double CompletionRate { get; set; }
    public List<TrendDataPointDto> TrendData { get; set; } = new();
    public List<DepartmentTaskCountDto> ByDepartment { get; set; } = new();
}

public class TrendDataPointDto
{
    public DateOnly Date { get; set; }
    public int Completed { get; set; }
    public int Pending { get; set; }
}

public class DepartmentTaskCountDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int Completed { get; set; }
    public int Pending { get; set; }
}


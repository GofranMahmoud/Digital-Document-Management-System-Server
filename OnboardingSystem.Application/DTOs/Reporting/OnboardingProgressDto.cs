namespace OnboardingSystem.Application.DTOs.Reporting;

public class OnboardingProgressDto
{
    public int TotalOnboarding { get; set; }
    public int CompletedOnboarding { get; set; }
    public int InProgressOnboarding { get; set; }
    public int NotStartedOnboarding { get; set; }
    public double AverageCompletionDays { get; set; }
    public List<DepartmentOnboardingDto> OnboardingByDepartment { get; set; } = new();
}

public class DepartmentOnboardingDto
{
    public int DepartmentId { get; set; }
    public string DepartmentName { get; set; } = string.Empty;
    public int Total { get; set; }
    public int Completed { get; set; }
    public int InProgress { get; set; }
    public int NotStarted { get; set; }
}


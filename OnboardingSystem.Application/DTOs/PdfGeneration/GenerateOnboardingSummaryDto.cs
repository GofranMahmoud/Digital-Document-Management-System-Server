namespace OnboardingSystem.Application.DTOs.PdfGeneration;

public class GenerateOnboardingSummaryDto
{
    public int EmployeeId { get; set; }
    public bool IncludeCompletedTasks { get; set; } = true;
    public bool IncludePendingTasks { get; set; } = true;
    public bool IncludeDocuments { get; set; } = true;
}


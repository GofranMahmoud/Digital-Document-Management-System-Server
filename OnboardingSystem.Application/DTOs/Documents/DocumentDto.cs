namespace OnboardingSystem.Application.DTOs.Documents;

public class DocumentDto
{
    public int Id { get; set; }
    public int EmployeeTaskId { get; set; }
    public string EmployeeTaskTitle { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public bool IsCurrent { get; set; }
    public int VersionNumber { get; set; }
    public DateTime? CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}


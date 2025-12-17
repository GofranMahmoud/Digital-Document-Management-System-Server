namespace OnboardingSystem.Application.DTOs.Documents;

public class CreateDocumentDto
{
    public int EmployeeTaskId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
}


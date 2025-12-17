namespace OnboardingSystem.Application.DTOs.Documents;

public class UpdateDocumentDto
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public bool IsCurrent { get; set; }
}


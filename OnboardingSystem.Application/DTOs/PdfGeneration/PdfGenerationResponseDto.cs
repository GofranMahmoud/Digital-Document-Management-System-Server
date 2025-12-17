namespace OnboardingSystem.Application.DTOs.PdfGeneration;

public class PdfGenerationResponseDto
{
    public string PdfId { get; set; } = string.Empty;
    public string FileName { get; set; } = string.Empty;
    public DateTime GeneratedAt { get; set; }
    public string DownloadUrl { get; set; } = string.Empty;
}


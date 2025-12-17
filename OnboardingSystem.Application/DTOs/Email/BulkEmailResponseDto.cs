namespace OnboardingSystem.Application.DTOs.Email;

public class BulkEmailResponseDto
{
    public int TotalSent { get; set; }
    public int TotalFailed { get; set; }
    public DateTime SentAt { get; set; }
    public List<EmailResultDto> Results { get; set; } = new();
}


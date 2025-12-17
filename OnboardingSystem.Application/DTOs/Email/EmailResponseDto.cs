namespace OnboardingSystem.Application.DTOs.Email;

public class EmailResponseDto
{
    public string MessageId { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public List<string> Recipients { get; set; } = new();
    public string Status { get; set; } = string.Empty;
}


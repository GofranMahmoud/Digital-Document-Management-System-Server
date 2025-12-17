namespace OnboardingSystem.Application.DTOs.Email;

public class SendEmailDto
{
    public List<string> To { get; set; } = new();
    public List<string>? Cc { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public bool IsHtml { get; set; } = true;
}


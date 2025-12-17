namespace OnboardingSystem.Application.DTOs.Email;

public class EmailResultDto
{
    public int EmployeeId { get; set; }
    public string EmployeeEmail { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string? MessageId { get; set; }
    public string? ErrorMessage { get; set; }
}


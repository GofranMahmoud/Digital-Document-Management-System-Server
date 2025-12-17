namespace OnboardingSystem.Application.DTOs.Email;

public class TaskAlertEmailDto
{
    public int EmployeeTaskId { get; set; }
    public string AlertType { get; set; } = string.Empty; 
    public bool SendToEmployee { get; set; } = true;
    public bool SendToHR { get; set; } = true;
    public string? CustomMessage { get; set; }
}


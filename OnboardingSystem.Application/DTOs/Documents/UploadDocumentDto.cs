using Microsoft.AspNetCore.Http;

namespace OnboardingSystem.Application.DTOs.Documents;

public class UploadDocumentDto
{
    public int EmployeeTaskId { get; set; }
    public string? FileName { get; set; }

    public IFormFile File { get; set; }

}


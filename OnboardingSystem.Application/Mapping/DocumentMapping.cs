using OnboardingSystem.Application.DTOs.Documents;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Domain.Entities.Documents;

namespace OnboardingSystem.Application.Mapping;

public class DocumentMapping : IDocumentMapping
{
    public DocumentDto MapToDto(Document document)
    {
        return new DocumentDto
        {
            Id = document.Id,
            EmployeeTaskId = document.EmployeeTaskId,
            EmployeeTaskTitle = document.EmployeeTask?.Title ?? string.Empty,
            FileName = document.FileName,
            FilePath = document.FilePath,
            IsCurrent = document.IsCurrent,
            VersionNumber = document.VersionNumber,
            CreatedAt = document.CreatedAt,
            UpdatedAt = document.UpdatedAt
        };
    }
}


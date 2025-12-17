using OnboardingSystem.Application.DTOs.Documents;
using OnboardingSystem.Domain.Entities.Documents;

namespace OnboardingSystem.Application.Interfaces.Mapping;

public interface IDocumentMapping
{
    DocumentDto MapToDto(Document document);
}


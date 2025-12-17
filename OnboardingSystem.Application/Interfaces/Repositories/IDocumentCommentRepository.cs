using OnboardingSystem.Domain.Entities.Documents;

namespace OnboardingSystem.Application.Interfaces.Repositories;

public interface IDocumentCommentRepository
{
    Task<DocumentComment?> GetByIdAsync(int id);
    Task<List<DocumentComment>> GetByDocumentIdAsync(int documentId);
    Task<DocumentComment> AddAsync(DocumentComment documentComment);
    Task<DocumentComment> UpdateAsync(DocumentComment documentComment);
    Task<bool> DeleteAsync(int id);
}


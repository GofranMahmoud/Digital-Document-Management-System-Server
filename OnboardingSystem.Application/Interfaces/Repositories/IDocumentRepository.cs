using OnboardingSystem.Domain.Entities.Documents;

namespace OnboardingSystem.Application.Interfaces.Repositories;

public interface IDocumentRepository
{
    Task<Document> AddAsync(Document document);
    Task<Document> UpdateAsync(Document document);
    Task<bool> DeleteAsync(int id);
    Task<Document?> GetByIdAsync(int id);
    Task<List<Document>> GetByEmployeeTaskIdAsync(int employeeTaskId);
    Task<List<Document>> GetCurrentDocumentsByTaskIdAsync(int employeeTaskId);
    Task<List<Document>> GetAllAsync();
}


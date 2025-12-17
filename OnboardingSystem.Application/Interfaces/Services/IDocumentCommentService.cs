using OnboardingSystem.Application.DTOs.DocumentComments;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface IDocumentCommentService
{
    Task<DocumentCommentDto?> GetByIdAsync(int id, string? currentUserId = null, string? currentUserRole = null);
    Task<List<DocumentCommentDto>> GetByDocumentIdAsync(int documentId, string? currentUserId = null, string? currentUserRole = null);
    Task<DocumentCommentDto> CreateAsync(CreateDocumentCommentDto createDto, string? currentUserId = null, string? currentUserRole = null);
    Task<DocumentCommentDto> UpdateAsync(int id, UpdateDocumentCommentDto updateDto, string? currentUserId = null, string? currentUserRole = null);
    Task<bool> ResolveAsync(int id, string? currentUserId = null, string? currentUserRole = null);
    Task<bool> DeleteAsync(int id, string? currentUserId = null, string? currentUserRole = null);
}


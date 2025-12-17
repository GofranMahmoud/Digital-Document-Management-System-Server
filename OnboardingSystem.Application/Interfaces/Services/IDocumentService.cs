using Microsoft.AspNetCore.Http;
using OnboardingSystem.Application.DTOs.Documents;
using OnboardingSystem.Application.DTOs.Search;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface IDocumentService
{
    Task<DocumentDto> CreateDocumentAsync(CreateDocumentDto createDto, string? currentUserId = null, string? currentUserRole = null);
    Task<DocumentDto> UpdateDocumentAsync(int id, UpdateDocumentDto updateDto, string? currentUserId = null, string? currentUserRole = null);
    Task<bool> DeleteDocumentAsync(int id, string? currentUserId = null, string? currentUserRole = null);
    Task<DocumentDto?> GetDocumentByIdAsync(int id, string? currentUserId = null, string? currentUserRole = null);
    Task<List<DocumentDto>> GetDocumentsByEmployeeTaskIdAsync(int employeeTaskId, string? currentUserId = null, string? currentUserRole = null);
    Task<List<DocumentDto>> GetCurrentDocumentsByTaskIdAsync(int employeeTaskId, string? currentUserId = null, string? currentUserRole = null);

    Task<List<DocumentDto>> GetAllDocumentsAsync(string? currentUserId = null, string? currentUserRole = null);
    Task<DocumentDto> UploadDocumentAsync(IFormFile file, int employeeTaskId, string? currentUserId = null, string? currentUserRole = null);
    Task<(byte[] fileBytes, string fileName, string contentType)> DownloadDocumentAsync(int id, string? currentUserId = null, string? currentUserRole = null);
    Task<SearchResultDto<DocumentDto>> SearchDocumentsAsync(DocumentSearchDto searchDto, string? currentUserId = null, string? currentUserRole = null);
}


using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.DocumentComments;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Entities.Documents;

namespace OnboardingSystem.Application.Services;

public class DocumentCommentService(IDocumentCommentRepository _documentCommentRepository,
                                    IDocumentRepository _documentRepository,
                                    ILogger<DocumentCommentService> _logger) : IDocumentCommentService
{
    public async Task<DocumentCommentDto?> GetByIdAsync(int id, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(GetByIdAsync), id);
            var comment = await _documentCommentRepository.GetByIdAsync(id);
            if (comment == null)
            {
                _logger.LogWarning("DocumentComment with id {Id} not found", id);
                return null;
            }

            if (currentUserRole == "Employee" && currentUserId != null)
            {
                var document = await _documentRepository.GetByIdAsync(comment.DocumentId);
                if (document?.EmployeeTask?.UserId.ToString() != currentUserId)
                {
                    _logger.LogWarning("Employee {UserId} tried to access comment {CommentId} on another employee's document", currentUserId, id);
                    throw new UnauthorizedAccessException("You are not allowed to access this comment.");
                }
            }

            var result = MapToDto(comment);
            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(GetByIdAsync), id);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(GetByIdAsync), id);
            throw;
        }
    }

    public async Task<List<DocumentCommentDto>> GetByDocumentIdAsync(int documentId, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for documentId {DocumentId}", nameof(GetByDocumentIdAsync), documentId);
            
            if (currentUserRole == "Employee" && currentUserId != null)
            {
                var document = await _documentRepository.GetByIdAsync(documentId);
                if (document?.EmployeeTask?.UserId.ToString() != currentUserId)
                {
                    _logger.LogWarning("Employee {UserId} tried to access comments on another employee's document {DocumentId}", currentUserId, documentId);
                    throw new UnauthorizedAccessException("You are not allowed to access comments on this document.");
                }
            }

            var comments = await _documentCommentRepository.GetByDocumentIdAsync(documentId);
            var result = comments.Select(MapToDto).ToList();
            _logger.LogInformation("End: {MethodName} for documentId {DocumentId}", nameof(GetByDocumentIdAsync), documentId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for documentId {DocumentId}", nameof(GetByDocumentIdAsync), documentId);
            throw;
        }
    }

    public async Task<DocumentCommentDto> CreateAsync(CreateDocumentCommentDto createDto, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateAsync));

            if (string.IsNullOrEmpty(currentUserId))
            {
                throw new UnauthorizedAccessException("User ID is required to create a comment.");
            }

            if (currentUserRole == "Employee")
            {
                var document = await _documentRepository.GetByIdAsync(createDto.DocumentId);
                if (document?.EmployeeTask?.UserId.ToString() != currentUserId)
                {
                    _logger.LogWarning("Employee {UserId} tried to comment on another employee's document {DocumentId}", currentUserId, createDto.DocumentId);
                    throw new UnauthorizedAccessException("You are not allowed to comment on this document.");
                }
            }

            var comment = new DocumentComment
            {
                DocumentId = createDto.DocumentId,
                CommentText = createDto.CommentText,
                CommentedBy = int.Parse(currentUserId),
                IsResolved = false,
                CreatedAt = DateTime.UtcNow
            };

            var created = await _documentCommentRepository.AddAsync(comment);
            var result = MapToDto(created);
            _logger.LogInformation("End: {MethodName}", nameof(CreateAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateAsync));
            throw;
        }
    }

    public async Task<DocumentCommentDto> UpdateAsync(int id, UpdateDocumentCommentDto updateDto, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(UpdateAsync), id);

            var comment = await _documentCommentRepository.GetByIdAsync(id);
            if (comment == null)
            {
                _logger.LogWarning("DocumentComment with id {Id} not found", id);
                throw new KeyNotFoundException($"DocumentComment with id {id} not found.");
            }

            if (currentUserRole != "HR" && currentUserRole != "Admin" && comment.CommentedBy.ToString() != currentUserId)
            {
                _logger.LogWarning("User {UserId} tried to update comment {CommentId} created by {CommentedBy}", currentUserId, id, comment.CommentedBy);
                throw new UnauthorizedAccessException("You are not allowed to update this comment.");
            }

            comment.CommentText = updateDto.CommentText;
            comment.UpdatedAt = DateTime.UtcNow;

            var updated = await _documentCommentRepository.UpdateAsync(comment);
            var result = MapToDto(updated);
            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(UpdateAsync), id);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(UpdateAsync), id);
            throw;
        }
    }

    public async Task<bool> ResolveAsync(int id, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(ResolveAsync), id);

            if (currentUserRole != "HR" && currentUserRole != "Admin")
            {
                throw new UnauthorizedAccessException("Only HR and Admin can resolve comments.");
            }

            var comment = await _documentCommentRepository.GetByIdAsync(id);
            if (comment == null)
            {
                _logger.LogWarning("DocumentComment with id {Id} not found", id);
                return false;
            }

            comment.IsResolved = true;
            comment.ResolvedAt = DateTime.UtcNow;
            comment.ResolvedBy = int.Parse(currentUserId!);

            await _documentCommentRepository.UpdateAsync(comment);
            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(ResolveAsync), id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(ResolveAsync), id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(DeleteAsync), id);

            var comment = await _documentCommentRepository.GetByIdAsync(id);
            if (comment == null)
            {
                _logger.LogWarning("DocumentComment with id {Id} not found", id);
                return false;
            }

            if (currentUserRole != "HR" && currentUserRole != "Admin" && comment.CommentedBy.ToString() != currentUserId)
            {
                _logger.LogWarning("User {UserId} tried to delete comment {CommentId} created by {CommentedBy}", currentUserId, id, comment.CommentedBy);
                throw new UnauthorizedAccessException("You are not allowed to delete this comment.");
            }

            var deleted = await _documentCommentRepository.DeleteAsync(id);
            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(DeleteAsync), id);
            return deleted;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(DeleteAsync), id);
            throw;
        }
    }

    private static DocumentCommentDto MapToDto(DocumentComment comment)
    {
        return new DocumentCommentDto
        {
            Id = comment.Id,
            DocumentId = comment.DocumentId,
            CommentText = comment.CommentText,
            CommentedBy = comment.CommentedBy,
            CommentedByName = comment.CommentedByUser?.DisplayName ?? string.Empty,
            IsResolved = comment.IsResolved,
            ResolvedAt = comment.ResolvedAt,
            ResolvedBy = comment.ResolvedBy,
            CreatedAt = comment.CreatedAt,
            UpdatedAt = comment.UpdatedAt
        };
    }
}


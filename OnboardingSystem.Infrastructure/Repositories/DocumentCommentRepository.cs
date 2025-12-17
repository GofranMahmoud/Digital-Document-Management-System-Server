using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.Interfaces.Data;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Domain.Entities.Documents;

namespace OnboardingSystem.Infrastructure.Repositories;

public class DocumentCommentRepository(IOnboardingDbContext _context,
                                      ILogger<DocumentCommentRepository> _logger) : IDocumentCommentRepository
{
    public async Task<DocumentComment?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(GetByIdAsync), id);
            var result = await _context.DocumentComments
                .Include(dc => dc.CommentedByUser)
                .Include(dc => dc.Document)
                .FirstOrDefaultAsync(dc => dc.Id == id);
            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(GetByIdAsync), id);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(GetByIdAsync), id);
            throw;
        }
    }

    public async Task<List<DocumentComment>> GetByDocumentIdAsync(int documentId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for documentId {DocumentId}", nameof(GetByDocumentIdAsync), documentId);
            var result = await _context.DocumentComments
                .Include(dc => dc.CommentedByUser)
                .Where(dc => dc.DocumentId == documentId)
                .OrderByDescending(dc => dc.CreatedAt)
                .ToListAsync();
            _logger.LogInformation("End: {MethodName} for documentId {DocumentId}", nameof(GetByDocumentIdAsync), documentId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for documentId {DocumentId}", nameof(GetByDocumentIdAsync), documentId);
            throw;
        }
    }

    public async Task<DocumentComment> AddAsync(DocumentComment documentComment)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(AddAsync));
            await _context.DocumentComments.AddAsync(documentComment);
            await _context.SaveChangesAsync();
            _logger.LogInformation("End: {MethodName}", nameof(AddAsync));
            return documentComment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(AddAsync));
            throw;
        }
    }

    public async Task<DocumentComment> UpdateAsync(DocumentComment documentComment)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(UpdateAsync), documentComment.Id);
            _context.DocumentComments.Update(documentComment);
            await _context.SaveChangesAsync();
            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(UpdateAsync), documentComment.Id);
            return documentComment;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(UpdateAsync), documentComment.Id);
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(DeleteAsync), id);
            var documentComment = await _context.DocumentComments.FindAsync(id);
            if (documentComment == null)
            {
                _logger.LogWarning("DocumentComment with id {Id} not found", id);
                return false;
            }

            _context.DocumentComments.Remove(documentComment);
            await _context.SaveChangesAsync();
            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(DeleteAsync), id);
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(DeleteAsync), id);
            throw;
        }
    }
}


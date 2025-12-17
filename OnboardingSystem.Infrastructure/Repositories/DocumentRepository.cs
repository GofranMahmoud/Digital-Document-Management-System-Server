using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.Interfaces.Data;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Domain.Entities.Documents;

namespace OnboardingSystem.Infrastructure.Repositories;

public class DocumentRepository (IOnboardingDbContext _context,
                                 ILogger<DocumentRepository> _logger): IDocumentRepository
{
   
    public async Task<Document> AddAsync(Document document)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(AddAsync));

            if (document.IsCurrent)
            {
                var existingDocuments = await _context.Documents
                    .Where(d => d.EmployeeTaskId == document.EmployeeTaskId && d.IsCurrent)
                    .ToListAsync();

                foreach (var existingDoc in existingDocuments)
                {
                    existingDoc.IsCurrent = false;
                }
            }

            await _context.Documents.AddAsync(document);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(AddAsync));
            return document;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(AddAsync));
            throw;
        }
    }

    public async Task<Document> UpdateAsync(Document document)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateAsync));

            if (document.IsCurrent)
            {
                var existingDocuments = await _context.Documents
                    .Where(d => d.EmployeeTaskId == document.EmployeeTaskId && d.Id != document.Id && d.IsCurrent)
                    .ToListAsync();

                foreach (var existingDoc in existingDocuments)
                {
                    existingDoc.IsCurrent = false;
                }
            }

            _context.Documents.Update(document);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(UpdateAsync));
            return document;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateAsync));
            throw;
        }
    }

    public async Task<bool> DeleteAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteAsync));

            var document = await _context.Documents.FindAsync(id);
            if (document == null)
            {
                _logger.LogWarning("Document with id {Id} not found", id);
                return false;
            }

            _context.Documents.Remove(document);
            await _context.SaveChangesAsync();

            _logger.LogInformation("End: {MethodName}", nameof(DeleteAsync));
            return true;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteAsync));
            throw;
        }
    }

    public async Task<Document?> GetByIdAsync(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByIdAsync));

            var document = await _context.Documents
                .Include(d => d.EmployeeTask)
                    .ThenInclude(et => et.User)
                .AsNoTracking()
                .FirstOrDefaultAsync(x => x.Id == id);

            _logger.LogInformation("End: {MethodName}", nameof(GetByIdAsync));
            return document;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByIdAsync));
            throw;
        }
    }

    public async Task<List<Document>> GetByEmployeeTaskIdAsync(int employeeTaskId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetByEmployeeTaskIdAsync));

            var documents = await _context.Documents
                .Include(d => d.EmployeeTask)
                .AsNoTracking()
                .Where(x => x.EmployeeTaskId == employeeTaskId)
                .OrderByDescending(x => x.VersionNumber)
                .ThenByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetByEmployeeTaskIdAsync));
            return documents;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetByEmployeeTaskIdAsync));
            throw;
        }
    }

    public async Task<List<Document>> GetCurrentDocumentsByTaskIdAsync(int employeeTaskId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetCurrentDocumentsByTaskIdAsync));

            var documents = await _context.Documents
                .Include(d => d.EmployeeTask)
                .AsNoTracking()
                .Where(x => x.EmployeeTaskId == employeeTaskId && x.IsCurrent)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetCurrentDocumentsByTaskIdAsync));
            return documents;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetCurrentDocumentsByTaskIdAsync));
            throw;
        }
    }

    public async Task<List<Document>> GetAllAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllAsync));

            var documents = await _context.Documents
                .Include(d => d.EmployeeTask)
                .AsNoTracking()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllAsync));
            return documents;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllAsync));
            throw;
        }
    }
}


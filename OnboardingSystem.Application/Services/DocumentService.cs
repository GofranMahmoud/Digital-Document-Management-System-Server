using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Documents;
using OnboardingSystem.Application.DTOs.Search;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Entities.Documents;

namespace OnboardingSystem.Application.Services;

public class DocumentService (IDocumentRepository _documentRepository ,
                              IEmployeeTaskRepository _employeeTaskRepository ,
                              IDocumentMapping _documentMapping ,
                              IConfiguration _configuration,
                              ILogger<DocumentService> _logger) : IDocumentService
{
    public async Task<DocumentDto> CreateDocumentAsync(CreateDocumentDto createDto, string? currentUserId = null, string? currentUserRole = null)
    {
        _logger.LogInformation("Start: {MethodName}", nameof(CreateDocumentAsync));

        var employeeTask = await _employeeTaskRepository.GetByIdAsync(createDto.EmployeeTaskId);
        if (employeeTask == null)
            throw new KeyNotFoundException($"EmployeeTask with id {createDto.EmployeeTaskId} not found.");

        if (currentUserRole == "Employee" && employeeTask.UserId.ToString() != currentUserId)
            throw new UnauthorizedAccessException("You are not allowed to create a document for this task.");

        var existingDocuments = await _documentRepository.GetByEmployeeTaskIdAsync(createDto.EmployeeTaskId);
        var nextVersion = existingDocuments.Any() ? existingDocuments.Max(d => d.VersionNumber) + 1 : 1;

        var document = new Document
        {
            EmployeeTaskId = createDto.EmployeeTaskId,
            FileName = createDto.FileName,
            FilePath = createDto.FilePath,
            IsCurrent = true,
            VersionNumber = nextVersion,
            CreatedAt = DateTime.UtcNow,
        };

        var createdDocument = await _documentRepository.AddAsync(document);

        _logger.LogInformation("End: {MethodName}", nameof(CreateDocumentAsync));
        return _documentMapping.MapToDto(createdDocument);
    }
  
    public async Task<DocumentDto> UpdateDocumentAsync(int id, UpdateDocumentDto updateDto, string? currentUserId = null, string? currentUserRole = null)
    {
        _logger.LogInformation("Start: {MethodName}", nameof(UpdateDocumentAsync));

        var document = await _documentRepository.GetByIdAsync(id);
        if (document == null)
            throw new KeyNotFoundException($"Document with id {id} not found.");

        if (currentUserRole == "Employee" && document.EmployeeTask.UserId.ToString() != currentUserId)
            throw new UnauthorizedAccessException("You are not allowed to update this document.");

        document.FileName = updateDto.FileName;
        if (!string.IsNullOrEmpty(updateDto.FilePath))
        {
            document.FilePath = updateDto.FilePath;
        }
        document.IsCurrent = updateDto.IsCurrent;
        document.UpdatedAt = DateTime.UtcNow;

        var updatedDocument = await _documentRepository.UpdateAsync(document);

        _logger.LogInformation("End: {MethodName}", nameof(UpdateDocumentAsync));
        return _documentMapping.MapToDto(updatedDocument);
    }

    public async Task<bool> DeleteDocumentAsync(int id, string? currentUserId = null, string? currentUserRole = null)
    {
        _logger.LogInformation("Start: {MethodName}", nameof(DeleteDocumentAsync));

        var document = await _documentRepository.GetByIdAsync(id);
        if (document == null)
            return false;

        if (currentUserRole == "Employee" && document.EmployeeTask.UserId.ToString() != currentUserId)
            throw new UnauthorizedAccessException("You are not allowed to delete this document.");

        var result = await _documentRepository.DeleteAsync(id);

        _logger.LogInformation("End: {MethodName}", nameof(DeleteDocumentAsync));
        return result;
    }

    public async Task<DocumentDto?> GetDocumentByIdAsync(int id, string? currentUserId = null, string? currentUserRole = null)
    {
        _logger.LogInformation("Start: {MethodName}", nameof(GetDocumentByIdAsync));

        var document = await _documentRepository.GetByIdAsync(id);
        if (document == null) return null;

        if (currentUserRole == "Employee" && document.EmployeeTask.UserId.ToString() != currentUserId)
            throw new UnauthorizedAccessException("You are not allowed to access this document.");

        _logger.LogInformation("End: {MethodName}", nameof(GetDocumentByIdAsync));
        return _documentMapping.MapToDto(document);
    }

 
    public async Task<List<DocumentDto>> GetDocumentsByEmployeeTaskIdAsync(int employeeTaskId, string? currentUserId = null, string? currentUserRole = null)
    {
        _logger.LogInformation("Start: {MethodName}", nameof(GetDocumentsByEmployeeTaskIdAsync));

        var documents = await _documentRepository.GetByEmployeeTaskIdAsync(employeeTaskId);

        if (currentUserRole == "Employee")
            documents = documents.Where(d => d.EmployeeTask.UserId.ToString() == currentUserId).ToList();

        _logger.LogInformation("End: {MethodName}", nameof(GetDocumentsByEmployeeTaskIdAsync));
        return documents.Select(_documentMapping.MapToDto).ToList();
    }

    public async Task<List<DocumentDto>> GetCurrentDocumentsByTaskIdAsync(int employeeTaskId, string? currentUserId = null, string? currentUserRole = null)
    {
        _logger.LogInformation("Start: {MethodName}", nameof(GetCurrentDocumentsByTaskIdAsync));

        var documents = await _documentRepository.GetCurrentDocumentsByTaskIdAsync(employeeTaskId);

        if (currentUserRole == "Employee")
            documents = documents.Where(d => d.EmployeeTask.UserId.ToString() == currentUserId).ToList();

        _logger.LogInformation("End: {MethodName}", nameof(GetCurrentDocumentsByTaskIdAsync));
        return documents.Select(_documentMapping.MapToDto).ToList();
    }
  
    public async Task<List<DocumentDto>> GetAllDocumentsAsync(string? currentUserId = null, string? currentUserRole = null)
    {
        _logger.LogInformation("Start: {MethodName}", nameof(GetAllDocumentsAsync));

        var documents = await _documentRepository.GetAllAsync();

        if (currentUserRole == "Employee")
            documents = documents.Where(d => d.EmployeeTask.UserId.ToString() == currentUserId).ToList();

        _logger.LogInformation("End: {MethodName}", nameof(GetAllDocumentsAsync));
        return documents.Select(_documentMapping.MapToDto).ToList();
    }

    public async Task<DocumentDto> UploadDocumentAsync(IFormFile file, int employeeTaskId, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for task {TaskId}", nameof(UploadDocumentAsync), employeeTaskId);

            if (file == null || file.Length == 0)
            {
                throw new ArgumentException("File is required.");
            }

            var allowedExtensions = new[] { ".pdf" };
            var fileExtension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(fileExtension))
            {
                throw new ArgumentException("Only PDF files are allowed.");
            }

            const long maxFileSize = 10 * 1024 * 1024; 
            if (file.Length > maxFileSize)
            {
                throw new ArgumentException("File size must be less than or equal to 10 MB.");
            }

            var employeeTask = await _employeeTaskRepository.GetByIdAsync(employeeTaskId);
            if (employeeTask == null)
            {
                throw new KeyNotFoundException($"EmployeeTask with id {employeeTaskId} not found.");
            }

            if (currentUserRole == "Employee" && employeeTask.UserId.ToString() != currentUserId)
            {
                throw new UnauthorizedAccessException("You are not allowed to upload documents for this task.");
            }

            var storagePath = _configuration["FileStorage:Path"] ?? "wwwroot/uploads/documents";
            var taskFolder = Path.Combine(storagePath, employeeTaskId.ToString());
            Directory.CreateDirectory(taskFolder);

            var fileName = file.FileName;
            var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
            var filePath = Path.Combine(taskFolder, uniqueFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await file.CopyToAsync(stream);
            }

            var existingDocuments = await _documentRepository.GetByEmployeeTaskIdAsync(employeeTaskId);
            var nextVersion = existingDocuments.Any() ? existingDocuments.Max(d => d.VersionNumber) + 1 : 1;

            foreach (var existingDoc in existingDocuments.Where(d => d.IsCurrent))
            {
                existingDoc.IsCurrent = false;
                await _documentRepository.UpdateAsync(existingDoc);
            }

            var document = new Document
            {
                EmployeeTaskId = employeeTaskId,
                FileName = fileName,
                FilePath = filePath,
                IsCurrent = true,
                VersionNumber = nextVersion,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = currentUserId != null ? int.Parse(currentUserId) : null
            };

            var createdDocument = await _documentRepository.AddAsync(document);
            var result = _documentMapping.MapToDto(createdDocument);

            _logger.LogInformation("End: {MethodName} for task {TaskId}", nameof(UploadDocumentAsync), employeeTaskId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for task {TaskId}", nameof(UploadDocumentAsync), employeeTaskId);
            throw;
        }
    }

    public async Task<(byte[] fileBytes, string fileName, string contentType)> DownloadDocumentAsync(int id, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(DownloadDocumentAsync), id);

            var document = await _documentRepository.GetByIdAsync(id);
            if (document == null)
            {
                throw new KeyNotFoundException($"Document with id {id} not found.");
            }

            if (currentUserRole == "Employee" && document.EmployeeTask.UserId.ToString() != currentUserId)
            {
                throw new UnauthorizedAccessException("You are not allowed to download this document.");
            }

            if (!File.Exists(document.FilePath))
            {
                throw new FileNotFoundException($"File not found at path: {document.FilePath}");
            }

            var fileBytes = await File.ReadAllBytesAsync(document.FilePath);
            var fileName = document.FileName;
            var contentType = "application/pdf";

            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(DownloadDocumentAsync), id);
            return (fileBytes, fileName, contentType);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(DownloadDocumentAsync), id);
            throw;
        }
    }

    public async Task<SearchResultDto<DocumentDto>> SearchDocumentsAsync(DocumentSearchDto searchDto, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(SearchDocumentsAsync));

            var allDocuments = await _documentRepository.GetAllAsync();

            if (currentUserRole == "Employee" && currentUserId != null)
            {
                allDocuments = allDocuments.Where(d => d.EmployeeTask.UserId.ToString() == currentUserId).ToList();
            }

            var query = allDocuments.AsQueryable();

            if (searchDto.EmployeeTaskId.HasValue)
            {
                query = query.Where(d => d.EmployeeTaskId == searchDto.EmployeeTaskId.Value);
            }

            if (!string.IsNullOrEmpty(searchDto.FileName))
            {
                query = query.Where(d => d.FileName.Contains(searchDto.FileName, StringComparison.OrdinalIgnoreCase));
            }

            if (searchDto.IsCurrent.HasValue)
            {
                query = query.Where(d => d.IsCurrent == searchDto.IsCurrent.Value);
            }

            if (searchDto.EmployeeId.HasValue)
            {
                query = query.Where(d => d.EmployeeTask.UserId == searchDto.EmployeeId.Value);
            }

            if (searchDto.TaskTemplateId.HasValue)
            {
                query = query.Where(d => d.EmployeeTask.TaskTemplateId == searchDto.TaskTemplateId.Value);
            }

            if (searchDto.CreatedDateFrom.HasValue)
            {
                query = query.Where(d => d.CreatedAt >= searchDto.CreatedDateFrom.Value);
            }

            if (searchDto.CreatedDateTo.HasValue)
            {
                query = query.Where(d => d.CreatedAt <= searchDto.CreatedDateTo.Value);
            }

            query = searchDto.SortBy?.ToLowerInvariant() switch
            {
                "filename" => searchDto.SortOrder == "asc" ? query.OrderBy(d => d.FileName) : query.OrderByDescending(d => d.FileName),
                "versionnumber" => searchDto.SortOrder == "asc" ? query.OrderBy(d => d.VersionNumber) : query.OrderByDescending(d => d.VersionNumber),
                _ => searchDto.SortOrder == "asc" ? query.OrderBy(d => d.CreatedAt) : query.OrderByDescending(d => d.CreatedAt)
            };

            var totalCount = query.Count();
            var totalPages = (int)Math.Ceiling(totalCount / (double)searchDto.PageSize);

            var documents = query
                .Skip((searchDto.PageNumber - 1) * searchDto.PageSize)
                .Take(searchDto.PageSize)
                .ToList();

            var result = new SearchResultDto<DocumentDto>
            {
                Data = documents.Select(_documentMapping.MapToDto).ToList(),
                TotalCount = totalCount,
                PageNumber = searchDto.PageNumber,
                PageSize = searchDto.PageSize,
                TotalPages = totalPages,
                HasPreviousPage = searchDto.PageNumber > 1,
                HasNextPage = searchDto.PageNumber < totalPages
            };

            _logger.LogInformation("End: {MethodName}", nameof(SearchDocumentsAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(SearchDocumentsAsync));
            throw;
        }
    }

}


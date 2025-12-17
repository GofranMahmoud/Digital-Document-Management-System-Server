using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.Interfaces.Services;
using System.Security.Claims;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PdfViewerController( IDocumentService _documentService,
                                 ILogger<PdfViewerController> _logger) : ControllerBase
{
    [HttpGet("{documentId}")]
    [Authorize(Roles = "Employee,HR,Admin")]
    [Produces("application/pdf")]
    public async Task<IActionResult> GetPdf(int documentId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for document {DocumentId}", nameof(GetPdf), documentId);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var document = await _documentService.GetDocumentByIdAsync(documentId, currentUserId, currentUserRole);
            if (document == null)
            {
                _logger.LogWarning("Document with id {DocumentId} not found or access denied", documentId);
                return NotFound($"Document with id {documentId} not found.");
            }

            if (!System.IO.File.Exists(document.FilePath))
            {
                _logger.LogWarning("PDF file not found at path: {FilePath}", document.FilePath);
                return NotFound($"PDF file not found at path: {document.FilePath}");
            }

            var fileBytes = await System.IO.File.ReadAllBytesAsync(document.FilePath);

            _logger.LogInformation("End: {MethodName} for document {DocumentId}", nameof(GetPdf), documentId);
            return File(fileBytes, "application/pdf", document.FileName);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access attempt in {MethodName}", nameof(GetPdf));
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for document {DocumentId}", nameof(GetPdf), documentId);
            return StatusCode(500, "An error occurred while retrieving the PDF file.");
        }
    }

    [HttpGet("{documentId}/stream")]
    [Authorize(Roles = "Employee,HR,Admin")]
    [Produces("application/pdf")]
    public async Task<IActionResult> GetPdfStream(int documentId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for document {DocumentId}", nameof(GetPdfStream), documentId);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var document = await _documentService.GetDocumentByIdAsync(documentId, currentUserId, currentUserRole);
            if (document == null)
            {
                _logger.LogWarning("Document with id {DocumentId} not found or access denied", documentId);
                return NotFound($"Document with id {documentId} not found.");
            }

            if (!System.IO.File.Exists(document.FilePath))
            {
                _logger.LogWarning("PDF file not found at path: {FilePath}", document.FilePath);
                return NotFound($"PDF file not found at path: {document.FilePath}");
            }

            var fileStream = new FileStream(document.FilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
            
            _logger.LogInformation("End: {MethodName} for document {DocumentId}", nameof(GetPdfStream), documentId);
            return File(fileStream, "application/pdf", document.FileName);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access attempt in {MethodName}", nameof(GetPdfStream));
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for document {DocumentId}", nameof(GetPdfStream), documentId);
            return StatusCode(500, "An error occurred while retrieving the PDF file.");
        }
    }
}

using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Search;
using OnboardingSystem.Application.Interfaces.Services;
using System.Security.Claims;
using global::OnboardingSystem.Application.DTOs.Documents;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentController (IDocumentService _documentService,
                                 ILogger<DocumentController> _logger) : ControllerBase
{

    [HttpGet]
    [Authorize(Roles = "HR")]

    public async Task<ActionResult<List<DocumentDto>>> GetAllDocuments()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetAllDocuments));

            var documents = await _documentService.GetAllDocumentsAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetAllDocuments));
            return Ok(documents);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetAllDocuments));
            return StatusCode(500, "An error occurred while retrieving documents.");
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "HR,Employee")]

    public async Task<ActionResult<DocumentDto>> GetDocumentById(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetDocumentById));

            var document = await _documentService.GetDocumentByIdAsync(id);
            if (document == null)
            {
                _logger.LogWarning("Document with id {Id} not found", id);
                return NotFound($"Document with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(GetDocumentById));
            return Ok(document);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetDocumentById));
            return StatusCode(500, "An error occurred while retrieving the document.");
        }
    }

    [HttpGet("task/{employeeTaskId}")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<List<DocumentDto>>> GetDocumentsByTask(int employeeTaskId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetDocumentsByTask));

            var documents = await _documentService.GetDocumentsByEmployeeTaskIdAsync(employeeTaskId);

            _logger.LogInformation("End: {MethodName}", nameof(GetDocumentsByTask));
            return Ok(documents);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetDocumentsByTask));
            return StatusCode(500, "An error occurred while retrieving documents.");
        }
    }

    [HttpGet("task/{employeeTaskId}/current")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<List<DocumentDto>>> GetCurrentDocumentsByTask(int employeeTaskId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetCurrentDocumentsByTask));

            var documents = await _documentService.GetCurrentDocumentsByTaskIdAsync(employeeTaskId);

            _logger.LogInformation("End: {MethodName}", nameof(GetCurrentDocumentsByTask));
            return Ok(documents);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetCurrentDocumentsByTask));
            return StatusCode(500, "An error occurred while retrieving current documents.");
        }
    }

    [HttpPost]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<DocumentDto>> CreateDocument([FromBody] CreateDocumentDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateDocument));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateDocument");
                return BadRequest(ModelState);
            }

            var document = await _documentService.CreateDocumentAsync(createDto);

            _logger.LogInformation("End: {MethodName}", nameof(CreateDocument));
            return CreatedAtAction(nameof(GetDocumentById), new { id = document.Id }, document);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Entity not found in {MethodName}", nameof(CreateDocument));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateDocument));
            return StatusCode(500, "An error occurred while creating the document.");
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<DocumentDto>> UpdateDocument(int id, [FromBody] UpdateDocumentDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(UpdateDocument));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateDocument");
                return BadRequest(ModelState);
            }

            var document = await _documentService.UpdateDocumentAsync(id, updateDto);

            _logger.LogInformation("End: {MethodName}", nameof(UpdateDocument));
            return Ok(document);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Document not found in {MethodName}", nameof(UpdateDocument));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(UpdateDocument));
            return StatusCode(500, "An error occurred while updating the document.");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult> DeleteDocument(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(DeleteDocument));

            var deleted = await _documentService.DeleteDocumentAsync(id);
            if (!deleted)
            {
                _logger.LogWarning("Document with id {Id} not found for deletion", id);
                return NotFound($"Document with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName}", nameof(DeleteDocument));
            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(DeleteDocument));
            return StatusCode(500, "An error occurred while deleting the document.");
        }
    }

    [HttpPost("upload")]
    [Authorize(Roles = "HR,Employee")]
    [Consumes("multipart/form-data")]

    public async Task<ActionResult<DocumentDto>> UploadDocument([FromForm] UploadDocumentDto dto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for task {TaskId}", nameof(UploadDocument), dto.EmployeeTaskId);

            if (dto.File == null || dto.File.Length == 0)
            {
                _logger.LogWarning("No file provided in {MethodName}", nameof(UploadDocument));
                return BadRequest("File is required.");
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var document = await _documentService.UploadDocumentAsync(
                dto.File,
                dto.EmployeeTaskId,
                currentUserId,
                currentUserRole
            );

            _logger.LogInformation("End: {MethodName} for task {TaskId}", nameof(UploadDocument), dto.EmployeeTaskId);
            return Ok(document);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for task {TaskId}", nameof(UploadDocument), dto.EmployeeTaskId);
            return StatusCode(500, "An error occurred while uploading the document.");
        }
    }

    [HttpGet("{id}/download")]
    [Authorize(Roles = "HR,Employee,Admin")]
    public async Task<IActionResult> DownloadDocument(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(DownloadDocument), id);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var (fileBytes, fileName, contentType) = await _documentService.DownloadDocumentAsync(id, currentUserId, currentUserRole);

            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(DownloadDocument), id);
            return File(fileBytes, contentType, fileName);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Document not found in {MethodName}", nameof(DownloadDocument));
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access in {MethodName}", nameof(DownloadDocument));
            return Forbid(ex.Message);
        }
        catch (FileNotFoundException ex)
        {
            _logger.LogWarning(ex, "File not found in {MethodName}", nameof(DownloadDocument));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(DownloadDocument), id);
            return StatusCode(500, "An error occurred while downloading the document.");
        }
    }

    [HttpPost("search")]
    [Authorize(Roles = "HR,Employee")]
    public async Task<ActionResult<SearchResultDto<DocumentDto>>> SearchDocuments([FromBody] DocumentSearchDto searchDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(SearchDocuments));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for SearchDocuments");
                return BadRequest(ModelState);
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var result = await _documentService.SearchDocumentsAsync(searchDto, currentUserId, currentUserRole);

            _logger.LogInformation("End: {MethodName}", nameof(SearchDocuments));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(SearchDocuments));
            return StatusCode(500, "An error occurred while searching documents.");
        }
    }
}


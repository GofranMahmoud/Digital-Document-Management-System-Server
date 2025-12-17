using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.DocumentComments;
using OnboardingSystem.Application.Interfaces.Services;
using System.Security.Claims;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DocumentCommentController(IDocumentCommentService _documentCommentService,
                                       ILogger<DocumentCommentController> _logger) : ControllerBase
{
    [HttpGet("document/{documentId}")]
    [Authorize(Roles = "HR,Employee,Admin")]
    public async Task<ActionResult<List<DocumentCommentDto>>> GetCommentsByDocument(int documentId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for documentId {DocumentId}", nameof(GetCommentsByDocument), documentId);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var comments = await _documentCommentService.GetByDocumentIdAsync(documentId, currentUserId, currentUserRole);

            _logger.LogInformation("End: {MethodName} for documentId {DocumentId}", nameof(GetCommentsByDocument), documentId);
            return Ok(comments);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access in {MethodName}", nameof(GetCommentsByDocument));
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for documentId {DocumentId}", nameof(GetCommentsByDocument), documentId);
            return StatusCode(500, "An error occurred while retrieving comments.");
        }
    }

    [HttpPost]
    [Authorize(Roles = "HR,Employee,Admin")]
    public async Task<ActionResult<DocumentCommentDto>> CreateComment([FromBody] CreateDocumentCommentDto createDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(CreateComment));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for CreateComment");
                return BadRequest(ModelState);
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var comment = await _documentCommentService.CreateAsync(createDto, currentUserId, currentUserRole);

            _logger.LogInformation("End: {MethodName}", nameof(CreateComment));
            return CreatedAtAction(nameof(GetCommentById), new { id = comment.Id }, comment);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access in {MethodName}", nameof(CreateComment));
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(CreateComment));
            return StatusCode(500, "An error occurred while creating the comment.");
        }
    }

    [HttpGet("{id}")]
    [Authorize(Roles = "HR,Employee,Admin")]
    public async Task<ActionResult<DocumentCommentDto>> GetCommentById(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(GetCommentById), id);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var comment = await _documentCommentService.GetByIdAsync(id, currentUserId, currentUserRole);
            if (comment == null)
            {
                _logger.LogWarning("DocumentComment with id {Id} not found", id);
                return NotFound($"DocumentComment with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(GetCommentById), id);
            return Ok(comment);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access in {MethodName}", nameof(GetCommentById));
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(GetCommentById), id);
            return StatusCode(500, "An error occurred while retrieving the comment.");
        }
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "HR,Employee,Admin")]
    public async Task<ActionResult<DocumentCommentDto>> UpdateComment(int id, [FromBody] UpdateDocumentCommentDto updateDto)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(UpdateComment), id);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for UpdateComment");
                return BadRequest(ModelState);
            }

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var comment = await _documentCommentService.UpdateAsync(id, updateDto, currentUserId, currentUserRole);

            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(UpdateComment), id);
            return Ok(comment);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "DocumentComment not found in {MethodName}", nameof(UpdateComment));
            return NotFound(ex.Message);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access in {MethodName}", nameof(UpdateComment));
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(UpdateComment), id);
            return StatusCode(500, "An error occurred while updating the comment.");
        }
    }

    [HttpPatch("{id}/resolve")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<DocumentCommentDto>> ResolveComment(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(ResolveComment), id);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var resolved = await _documentCommentService.ResolveAsync(id, currentUserId, currentUserRole);
            if (!resolved)
            {
                _logger.LogWarning("DocumentComment with id {Id} not found for resolution", id);
                return NotFound($"DocumentComment with id {id} not found.");
            }

            var comment = await _documentCommentService.GetByIdAsync(id, currentUserId, currentUserRole);

            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(ResolveComment), id);
            return Ok(comment);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access in {MethodName}", nameof(ResolveComment));
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(ResolveComment), id);
            return StatusCode(500, "An error occurred while resolving the comment.");
        }
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult> DeleteComment(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for id {Id}", nameof(DeleteComment), id);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var deleted = await _documentCommentService.DeleteAsync(id, currentUserId, currentUserRole);
            if (!deleted)
            {
                _logger.LogWarning("DocumentComment with id {Id} not found for deletion", id);
                return NotFound($"DocumentComment with id {id} not found.");
            }

            _logger.LogInformation("End: {MethodName} for id {Id}", nameof(DeleteComment), id);
            return NoContent();
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access in {MethodName}", nameof(DeleteComment));
            return Forbid(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for id {Id}", nameof(DeleteComment), id);
            return StatusCode(500, "An error occurred while deleting the comment.");
        }
    }
}


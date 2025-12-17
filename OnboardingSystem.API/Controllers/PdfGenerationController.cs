using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.PdfGeneration;
using OnboardingSystem.Application.Interfaces.Services;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PdfGenerationController(IPdfGenerationService _pdfGenerationService,
                                     ILogger<PdfGenerationController> _logger) : ControllerBase
{
    [HttpPost("onboarding-summary")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<PdfGenerationResponseDto>> GenerateOnboardingSummary([FromBody] GenerateOnboardingSummaryDto request)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GenerateOnboardingSummary));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for GenerateOnboardingSummary");
                return BadRequest(ModelState);
            }

            var result = await _pdfGenerationService.GenerateOnboardingSummaryAsync(request);

            _logger.LogInformation("End: {MethodName}", nameof(GenerateOnboardingSummary));
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Entity not found in {MethodName}", nameof(GenerateOnboardingSummary));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GenerateOnboardingSummary));
            return StatusCode(500, "An error occurred while generating the PDF.");
        }
    }

    [HttpGet("download")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<IActionResult> DownloadGeneratedPdf([FromQuery] string pdfId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for pdfId {PdfId}", nameof(DownloadGeneratedPdf), pdfId);

            if (string.IsNullOrEmpty(pdfId))
            {
                return BadRequest("pdfId is required.");
            }

            var (fileBytes, fileName) = await _pdfGenerationService.GetGeneratedPdfAsync(pdfId);

            _logger.LogInformation("End: {MethodName} for pdfId {PdfId}", nameof(DownloadGeneratedPdf), pdfId);
            return File(fileBytes, "application/pdf", fileName);
        }
        catch (FileNotFoundException ex)
        {
            _logger.LogWarning(ex, "PDF not found in {MethodName}", nameof(DownloadGeneratedPdf));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for pdfId {PdfId}", nameof(DownloadGeneratedPdf), pdfId);
            return StatusCode(500, "An error occurred while downloading the PDF.");
        }
    }


}


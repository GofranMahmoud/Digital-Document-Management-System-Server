using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Email;
using OnboardingSystem.Application.Interfaces.Services;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class EmailController(IEmailService _emailService,
                              ILogger<EmailController> _logger) : ControllerBase
{
    [HttpPost("send")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<EmailResponseDto>> SendEmail([FromBody] SendEmailDto request)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(SendEmail));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for SendEmail");
                return BadRequest(ModelState);
            }

            var result = await _emailService.SendEmailAsync(request);

            _logger.LogInformation("End: {MethodName}", nameof(SendEmail));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(SendEmail));
            return StatusCode(500, "An error occurred while sending the email.");
        }
    }

    [HttpPost("daily-summary")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<EmailResponseDto>> SendDailySummary([FromBody] DailySummaryEmailDto request)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(SendDailySummary));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for SendDailySummary");
                return BadRequest(ModelState);
            }

            var result = await _emailService.SendDailySummaryAsync(request);

            _logger.LogInformation("End: {MethodName}", nameof(SendDailySummary));
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Entity not found in {MethodName}", nameof(SendDailySummary));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(SendDailySummary));
            return StatusCode(500, "An error occurred while sending the daily summary.");
        }
    }

    [HttpPost("task-alert")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<EmailResponseDto>> SendTaskAlert([FromBody] TaskAlertEmailDto request)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(SendTaskAlert));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for SendTaskAlert");
                return BadRequest(ModelState);
            }

            var result = await _emailService.SendTaskAlertAsync(request);

            _logger.LogInformation("End: {MethodName}", nameof(SendTaskAlert));
            return Ok(result);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Entity not found in {MethodName}", nameof(SendTaskAlert));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(SendTaskAlert));
            return StatusCode(500, "An error occurred while sending the task alert.");
        }
    }

    [HttpPost("bulk-daily-summaries")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<BulkEmailResponseDto>> SendBulkDailySummaries([FromBody] BulkDailySummariesDto request)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(SendBulkDailySummaries));

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("Invalid model state for SendBulkDailySummaries");
                return BadRequest(ModelState);
            }

            var result = await _emailService.SendBulkDailySummariesAsync(request);

            _logger.LogInformation("End: {MethodName}", nameof(SendBulkDailySummaries));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(SendBulkDailySummaries));
            return StatusCode(500, "An error occurred while sending bulk daily summaries.");
        }
    }
}


using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Reporting;
using OnboardingSystem.Application.Interfaces.Services;
using System.Security.Claims;

namespace OnboardingSystem.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ReportingController(IReportingService _reportingService,
                                 ILogger<ReportingController> _logger) : ControllerBase
{
    [HttpGet("dashboard-statistics")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<DashboardStatisticsDto>> GetDashboardStatistics()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetDashboardStatistics));

            var result = await _reportingService.GetDashboardStatisticsAsync();

            _logger.LogInformation("End: {MethodName}", nameof(GetDashboardStatistics));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetDashboardStatistics));
            return StatusCode(500, "An error occurred while retrieving dashboard statistics.");
        }
    }

    [HttpGet("onboarding-progress")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<OnboardingProgressDto>> GetOnboardingProgress([FromQuery] int? departmentId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetOnboardingProgress));

            var result = await _reportingService.GetOnboardingProgressAsync(departmentId, startDate, endDate);

            _logger.LogInformation("End: {MethodName}", nameof(GetOnboardingProgress));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetOnboardingProgress));
            return StatusCode(500, "An error occurred while retrieving onboarding progress.");
        }
    }

    [HttpGet("task-progress")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<TaskProgressDto>> GetTaskProgress([FromQuery] int? employeeId, [FromQuery] int? taskTemplateId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTaskProgress));

            var result = await _reportingService.GetTaskProgressAsync(employeeId, taskTemplateId, startDate, endDate);

            _logger.LogInformation("End: {MethodName}", nameof(GetTaskProgress));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTaskProgress));
            return StatusCode(500, "An error occurred while retrieving task progress.");
        }
    }

    [HttpGet("employee-onboarding/{id}")]
    [Authorize(Roles = "HR,Employee,Admin")]
    public async Task<ActionResult<EmployeeOnboardingReportDto>> GetEmployeeOnboardingReport(int id)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for employee {Id}", nameof(GetEmployeeOnboardingReport), id);

            var currentUserId = User.FindFirstValue(ClaimTypes.NameIdentifier);
            var currentUserRole = User.FindFirstValue(ClaimTypes.Role);

            var result = await _reportingService.GetEmployeeOnboardingReportAsync(id, currentUserId, currentUserRole);

            _logger.LogInformation("End: {MethodName} for employee {Id}", nameof(GetEmployeeOnboardingReport), id);
            return Ok(result);
        }
        catch (UnauthorizedAccessException ex)
        {
            _logger.LogWarning(ex, "Unauthorized access in {MethodName}", nameof(GetEmployeeOnboardingReport));
            return Forbid(ex.Message);
        }
        catch (KeyNotFoundException ex)
        {
            _logger.LogWarning(ex, "Entity not found in {MethodName}", nameof(GetEmployeeOnboardingReport));
            return NotFound(ex.Message);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for employee {Id}", nameof(GetEmployeeOnboardingReport), id);
            return StatusCode(500, "An error occurred while retrieving the employee onboarding report.");
        }
    }

    [HttpGet("completed-vs-pending")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<ActionResult<CompletedVsPendingDto>> GetCompletedVsPending([FromQuery] int? departmentId, [FromQuery] DateTime? startDate, [FromQuery] DateTime? endDate)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetCompletedVsPending));

            var result = await _reportingService.GetCompletedVsPendingAsync(departmentId, startDate, endDate);

            _logger.LogInformation("End: {MethodName}", nameof(GetCompletedVsPending));
            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetCompletedVsPending));
            return StatusCode(500, "An error occurred while retrieving completed vs pending tasks.");
        }
    }

    [HttpGet("export-excel")]
    [Authorize(Roles = "HR,Admin")]
    public async Task<IActionResult> ExportExcel()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(ExportExcel));

            var excelBytes = await _reportingService.ExportToExcelAsync();

            _logger.LogInformation("End: {MethodName}", nameof(ExportExcel));
            return File(excelBytes,
                "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                $"system-report-{DateTime.Now:yyyyMMdd-HHmmss}.xlsx");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error in {MethodName}", nameof(ExportExcel));
            return StatusCode(500, "An error occurred while exporting the Excel report.");
        }
    }


}


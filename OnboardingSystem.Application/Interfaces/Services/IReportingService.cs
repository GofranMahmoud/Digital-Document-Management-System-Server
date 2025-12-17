using OnboardingSystem.Application.DTOs.Reporting;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface IReportingService
{
    Task<DashboardStatisticsDto> GetDashboardStatisticsAsync();
    Task<OnboardingProgressDto> GetOnboardingProgressAsync(int? departmentId = null, DateTime? startDate = null, DateTime? endDate = null);
    Task<TaskProgressDto> GetTaskProgressAsync(int? employeeId = null, int? taskTemplateId = null, DateTime? startDate = null, DateTime? endDate = null);
    Task<EmployeeOnboardingReportDto> GetEmployeeOnboardingReportAsync(int employeeId, string? currentUserId = null, string? currentUserRole = null);
    Task<CompletedVsPendingDto> GetCompletedVsPendingAsync(int? departmentId = null, DateTime? startDate = null, DateTime? endDate = null);

    Task<byte[]> ExportToExcelAsync();
}


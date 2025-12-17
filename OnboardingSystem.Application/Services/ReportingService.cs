using Microsoft.Extensions.Logging;
using OfficeOpenXml;
using OnboardingSystem.Application.DTOs.EmployeeTasks;
using OnboardingSystem.Application.DTOs.Reporting;
using OnboardingSystem.Application.Interfaces.Mapping;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using OnboardingSystem.Domain.Enums;
using TaskStatus = OnboardingSystem.Domain.Enums.TaskStatus;

namespace OnboardingSystem.Application.Services;

public class ReportingService(IUserRepository _userRepository,
                               IEmployeeTaskRepository _employeeTaskRepository,
                               IDocumentRepository _documentRepository,
                               IDepartmentRepository _departmentRepository,
                               IEmployeeTaskMapping _employeeTaskMapping,
                               ILogger<ReportingService> _logger) : IReportingService
{
    public async Task<DashboardStatisticsDto> GetDashboardStatisticsAsync()
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetDashboardStatisticsAsync));

            var employees = await _userRepository.GetAllAsync();
            var tasks = await _employeeTaskRepository.GetAllAsync();
            var documents = await _documentRepository.GetAllAsync();
            var departments = await _departmentRepository.GetAllAsync();

            var now = DateTime.UtcNow;
            var thisMonthStart = new DateTime(now.Year, now.Month, 1);
            var lastMonthStart = thisMonthStart.AddMonths(-1);
            var lastMonthEnd = thisMonthStart.AddDays(-1);

            var result = new DashboardStatisticsDto
            {
                TotalEmployees = employees.Count,
                ActiveEmployees = employees.Count(e => e.IsActive),
                OnboardingEmployees = employees.Count(e => e.Status == EmployeeStatus.Onboarding),
                TotalTasks = tasks.Count,
                CompletedTasks = tasks.Count(t => t.Status == TaskStatus.Completed),
                PendingTasks = tasks.Count(t => t.Status == TaskStatus.Pending),
                OverdueTasks = tasks.Count(t => t.DueDate < now && t.Status != TaskStatus.Completed && t.Status != TaskStatus.Canceled),
                TotalDocuments = documents.Count,
                DepartmentsCount = departments.Count(d => d.IsActive),
                TasksCompletedThisMonth = tasks.Count(t => t.CompletedAt >= thisMonthStart && t.Status == TaskStatus.Completed),
                TasksCompletedLastMonth = tasks.Count(t => t.CompletedAt >= lastMonthStart && t.CompletedAt <= lastMonthEnd && t.Status == TaskStatus.Completed)
            };

            _logger.LogInformation("End: {MethodName}", nameof(GetDashboardStatisticsAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetDashboardStatisticsAsync));
            throw;
        }
    }

    public async Task<OnboardingProgressDto> GetOnboardingProgressAsync(int? departmentId = null, DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetOnboardingProgressAsync));

            var employees = await _userRepository.GetAllAsync();
            var onboardingEmployees = employees.Where(e => e.Status == EmployeeStatus.Onboarding).ToList();

            if (departmentId.HasValue)
            {
                onboardingEmployees = onboardingEmployees.Where(e => e.DepartmentId == departmentId.Value).ToList();
            }

            if (startDate.HasValue)
            {
                onboardingEmployees = onboardingEmployees.Where(e => e.HireDate >= DateOnly.FromDateTime(startDate.Value)).ToList();
            }

            if (endDate.HasValue)
            {
                onboardingEmployees = onboardingEmployees.Where(e => e.HireDate <= DateOnly.FromDateTime(endDate.Value)).ToList();
            }

            var tasks = await _employeeTaskRepository.GetAllAsync();
            var employeeIds = onboardingEmployees.Select(e => e.Id).ToList();
            var employeeTasks = tasks.Where(t => employeeIds.Contains(t.UserId)).ToList();

            var completedCount = 0;
            var inProgressCount = 0;
            var notStartedCount = 0;
            var totalDays = 0;

            foreach (var employee in onboardingEmployees)
            {
                var empTasks = employeeTasks.Where(t => t.UserId == employee.Id).ToList();
                var completed = empTasks.Count(t => t.Status == TaskStatus.Completed);
                var inProgress = empTasks.Count(t => t.Status == TaskStatus.InProgress);
                var total = empTasks.Count;

                if (completed == total && total > 0)
                {
                    completedCount++;
                }
                else if (inProgress > 0 || completed > 0)
                {
                    inProgressCount++;
                }
                else
                {
                    notStartedCount++;
                }

                if (completed == total && total > 0)
                {
                    var days = (DateTime.UtcNow - employee.HireDate.ToDateTime(TimeOnly.MinValue)).Days;
                    totalDays += days;
                }
            }

            var avgDays = completedCount > 0 ? (double)totalDays / completedCount : 0;

            var byDepartment = onboardingEmployees
                .GroupBy(e => new { e.DepartmentId, DepartmentName = e.Department?.Name ?? "No Department" })
                .Select(g => new DepartmentOnboardingDto
                {
                    DepartmentId = g.Key.DepartmentId ?? 0,
                    DepartmentName = g.Key.DepartmentName,
                    Total = g.Count(),
                    Completed = g.Count(e => employeeTasks.Where(t => t.UserId == e.Id).All(t => t.Status == TaskStatus.Completed)),
                    InProgress = g.Count(e => employeeTasks.Where(t => t.UserId == e.Id).Any(t => t.Status == TaskStatus.InProgress || t.Status == TaskStatus.Pending)),
                    NotStarted = g.Count(e => !employeeTasks.Any(t => t.UserId == e.Id))
                })
                .ToList();

            var result = new OnboardingProgressDto
            {
                TotalOnboarding = onboardingEmployees.Count,
                CompletedOnboarding = completedCount,
                InProgressOnboarding = inProgressCount,
                NotStartedOnboarding = notStartedCount,
                AverageCompletionDays = avgDays,
                OnboardingByDepartment = byDepartment
            };

            _logger.LogInformation("End: {MethodName}", nameof(GetOnboardingProgressAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetOnboardingProgressAsync));
            throw;
        }
    }

    public async Task<TaskProgressDto> GetTaskProgressAsync(int? employeeId = null, int? taskTemplateId = null, DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetTaskProgressAsync));

            var tasks = await _employeeTaskRepository.GetAllAsync();

            if (employeeId.HasValue)
            {
                tasks = tasks.Where(t => t.UserId == employeeId.Value).ToList();
            }

            if (taskTemplateId.HasValue)
            {
                tasks = tasks.Where(t => t.TaskTemplateId == taskTemplateId.Value).ToList();
            }

            if (startDate.HasValue)
            {
                tasks = tasks.Where(t => t.CreatedAt >= startDate.Value).ToList();
            }

            if (endDate.HasValue)
            {
                tasks = tasks.Where(t => t.CreatedAt <= endDate.Value).ToList();
            }

            var now = DateTime.UtcNow;
            var total = tasks.Count;
            var pending = tasks.Count(t => t.Status == TaskStatus.Pending);
            var inProgress = tasks.Count(t => t.Status == TaskStatus.InProgress);
            var completed = tasks.Count(t => t.Status == TaskStatus.Completed);
            var canceled = tasks.Count(t => t.Status == TaskStatus.Canceled);
            var overdue = tasks.Count(t => t.DueDate < now && t.Status != TaskStatus.Completed && t.Status != TaskStatus.Canceled);
            var completionRate = total > 0 ? (double)completed / total * 100 : 0;

            var completedTasks = tasks.Where(t => t.Status == TaskStatus.Completed && t.CompletedAt.HasValue).ToList();
            var avgDays = completedTasks.Any() 
                ? completedTasks.Average(t => (t.CompletedAt!.Value - t.CreatedAt!.Value).TotalDays)
                : 0;

            var byStatus = Enum.GetValues<TaskStatus>()
                .Select(status => new TaskStatusCountDto
                {
                    Status = status,
                    StatusName = status.ToString(),
                    Count = tasks.Count(t => t.Status == status)
                })
                .ToList();

            var result = new TaskProgressDto
            {
                TotalTasks = total,
                PendingTasks = pending,
                InProgressTasks = inProgress,
                CompletedTasks = completed,
                CanceledTasks = canceled,
                OverdueTasks = overdue,
                CompletionRate = completionRate,
                AverageCompletionDays = avgDays,
                TasksByStatus = byStatus
            };

            _logger.LogInformation("End: {MethodName}", nameof(GetTaskProgressAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetTaskProgressAsync));
            throw;
        }
    }

    public async Task<EmployeeOnboardingReportDto> GetEmployeeOnboardingReportAsync(int employeeId, string? currentUserId = null, string? currentUserRole = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for employee {EmployeeId}", nameof(GetEmployeeOnboardingReportAsync), employeeId);

            if (currentUserRole == "Employee" && currentUserId != employeeId.ToString())
            {
                throw new UnauthorizedAccessException("You are not allowed to access this report.");
            }

            var employee = await _userRepository.GetByIdAsync(employeeId);
            if (employee == null)
            {
                throw new KeyNotFoundException($"Employee with id {employeeId} not found.");
            }

            var tasks = await _employeeTaskRepository.GetByEmployeeIdAsync(employeeId);
            var documents = await _documentRepository.GetAllAsync();
            var employeeDocuments = documents.Where(d => tasks.Any(t => t.Id == d.EmployeeTaskId)).ToList();

            var now = DateTime.UtcNow;
            var total = tasks.Count;
            var completed = tasks.Count(t => t.Status == TaskStatus.Completed);
            var pending = tasks.Count(t => t.Status == TaskStatus.Pending || t.Status == TaskStatus.InProgress);
            var overdue = tasks.Count(t => t.DueDate < now && t.Status != TaskStatus.Completed && t.Status != TaskStatus.Canceled);
            var completionPercentage = total > 0 ? (double)completed / total * 100 : 0;

            var daysSinceHire = (now - employee.HireDate.ToDateTime(TimeOnly.MinValue)).Days;
            var estimatedCompletion = pending > 0 ? now.AddDays((daysSinceHire / (double)completed) * pending) : (DateTime?)null;

            var result = new EmployeeOnboardingReportDto
            {
                EmployeeId = employee.Id,
                EmployeeName = $"{employee.FirstName} {employee.LastName}",
                HireDate = employee.HireDate,
                OnboardingStatus = employee.Status.ToString(),
                TotalTasks = total,
                CompletedTasks = completed,
                PendingTasks = pending,
                OverdueTasks = overdue,
                CompletionPercentage = completionPercentage,
                Tasks = tasks.Select(_employeeTaskMapping.MapToDto).ToList(),
                DocumentsCount = employeeDocuments.Count,
                DaysSinceHire = daysSinceHire,
                EstimatedCompletionDate = estimatedCompletion.HasValue ? DateOnly.FromDateTime(estimatedCompletion.Value) : null
            };

            _logger.LogInformation("End: {MethodName} for employee {EmployeeId}", nameof(GetEmployeeOnboardingReportAsync), employeeId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for employee {EmployeeId}", nameof(GetEmployeeOnboardingReportAsync), employeeId);
            throw;
        }
    }

    public async Task<CompletedVsPendingDto> GetCompletedVsPendingAsync(int? departmentId = null, DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(GetCompletedVsPendingAsync));

            var tasks = await _employeeTaskRepository.GetAllAsync();
            var employees = await _userRepository.GetAllAsync();

            if (departmentId.HasValue)
            {
                var departmentEmployeeIds = employees.Where(e => e.DepartmentId == departmentId.Value).Select(e => e.Id).ToList();
                tasks = tasks.Where(t => departmentEmployeeIds.Contains(t.UserId)).ToList();
            }

            if (startDate.HasValue)
            {
                tasks = tasks.Where(t => t.CreatedAt >= startDate.Value).ToList();
            }

            if (endDate.HasValue)
            {
                tasks = tasks.Where(t => t.CreatedAt <= endDate.Value).ToList();
            }

            var completed = tasks.Count(t => t.Status == TaskStatus.Completed);
            var pending = tasks.Count(t => t.Status == TaskStatus.Pending);
            var inProgress = tasks.Count(t => t.Status == TaskStatus.InProgress);
            var total = tasks.Count;
            var completionRate = total > 0 ? (double)completed / total * 100 : 0;

            var trendData = new List<TrendDataPointDto>();
            var end = DateTime.UtcNow.Date;
            var start = end.AddDays(-30);

            for (var date = start; date <= end; date = date.AddDays(1))
            {
                var dateTasks = tasks.Where(t => t.CreatedAt?.Date == date || t.CompletedAt?.Date == date).ToList();
                trendData.Add(new TrendDataPointDto
                {
                    Date = DateOnly.FromDateTime(date),
                    Completed = dateTasks.Count(t => t.CompletedAt?.Date == date),
                    Pending = dateTasks.Count(t => t.Status == TaskStatus.Pending && t.CreatedAt?.Date == date)
                });
            }

            var byDepartment = employees
                .Where(e => e.DepartmentId.HasValue)
                .GroupBy(e => new { e.DepartmentId, DepartmentName = e.Department?.Name ?? "Unknown" })
                .Select(g => new DepartmentTaskCountDto
                {
                    DepartmentId = g.Key.DepartmentId!.Value,
                    DepartmentName = g.Key.DepartmentName,
                    Completed = tasks.Count(t => g.Select(e => e.Id).Contains(t.UserId) && t.Status == TaskStatus.Completed),
                    Pending = tasks.Count(t => g.Select(e => e.Id).Contains(t.UserId) && (t.Status == TaskStatus.Pending || t.Status == TaskStatus.InProgress))
                })
                .ToList();

            var result = new CompletedVsPendingDto
            {
                CompletedTasks = completed,
                PendingTasks = pending,
                InProgressTasks = inProgress,
                CompletionRate = completionRate,
                TrendData = trendData,
                ByDepartment = byDepartment
            };

            _logger.LogInformation("End: {MethodName}", nameof(GetCompletedVsPendingAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(GetCompletedVsPendingAsync));
            throw;
        }
    }

    public async Task<byte[]> ExportToExcelAsync()
    {
        using (var package = new ExcelPackage())
        {
            var worksheet = package.Workbook.Worksheets.Add("System Report");


            return package.GetAsByteArray();
        }
    }
}


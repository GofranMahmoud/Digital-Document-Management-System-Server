using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.Email;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;

namespace OnboardingSystem.Application.Services;

public class EmailService(IUserRepository _userRepository,
                          IEmployeeTaskRepository _employeeTaskRepository,
                          IConfiguration _configuration,
                          ILogger<EmailService> _logger) : IEmailService
{
    public async Task<EmailResponseDto> SendEmailAsync(SendEmailDto request)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(SendEmailAsync));

            _logger.LogInformation("Sending email to {Recipients} with subject {Subject}", 
                string.Join(", ", request.To), request.Subject);

            var result = new EmailResponseDto
            {
                MessageId = Guid.NewGuid().ToString(),
                SentAt = DateTime.UtcNow,
                Recipients = request.To,
                Status = "Sent"
            };

            _logger.LogInformation("End: {MethodName}", nameof(SendEmailAsync));
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(SendEmailAsync));
            throw;
        }
    }

    public async Task<EmailResponseDto> SendDailySummaryAsync(DailySummaryEmailDto request)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for employee {EmployeeId}", nameof(SendDailySummaryAsync), request.EmployeeId);

            var employee = await _userRepository.GetByIdAsync(request.EmployeeId);
            if (employee == null)
            {
                throw new KeyNotFoundException($"Employee with id {request.EmployeeId} not found.");
            }

            var tasks = await _employeeTaskRepository.GetByEmployeeIdAsync(request.EmployeeId);
            var recipients = new List<string>();

            if (request.SendToEmployee && !string.IsNullOrEmpty(employee.Email))
            {
                recipients.Add(employee.Email);
            }

            if (request.SendToHR)
            {
                var hrEmail = _configuration["Email:HREmail"] ?? "hr@company.com";
                recipients.Add(hrEmail);
            }

            _logger.LogInformation("Sending daily summary to {Recipients} for employee {EmployeeId}", 
                string.Join(", ", recipients), request.EmployeeId);

            var result = new EmailResponseDto
            {
                MessageId = Guid.NewGuid().ToString(),
                SentAt = DateTime.UtcNow,
                Recipients = recipients,
                Status = "Sent"
            };

            _logger.LogInformation("End: {MethodName} for employee {EmployeeId}", nameof(SendDailySummaryAsync), request.EmployeeId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for employee {EmployeeId}", nameof(SendDailySummaryAsync), request.EmployeeId);
            throw;
        }
    }

    public async Task<EmailResponseDto> SendTaskAlertAsync(TaskAlertEmailDto request)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for task {TaskId}", nameof(SendTaskAlertAsync), request.EmployeeTaskId);

            var task = await _employeeTaskRepository.GetByIdAsync(request.EmployeeTaskId);
            if (task == null)
            {
                throw new KeyNotFoundException($"EmployeeTask with id {request.EmployeeTaskId} not found.");
            }

            var employee = await _userRepository.GetByIdAsync(task.UserId);
            var recipients = new List<string>();

            if (request.SendToEmployee && employee != null && !string.IsNullOrEmpty(employee.Email))
            {
                recipients.Add(employee.Email);
            }

            if (request.SendToHR)
            {
                var hrEmail = _configuration["Email:HREmail"] ?? "hr@company.com";
                recipients.Add(hrEmail);
            }

            _logger.LogInformation("Sending task alert ({AlertType}) to {Recipients} for task {TaskId}", 
                request.AlertType, string.Join(", ", recipients), request.EmployeeTaskId);

            var result = new EmailResponseDto
            {
                MessageId = Guid.NewGuid().ToString(),
                SentAt = DateTime.UtcNow,
                Recipients = recipients,
                Status = "Sent"
            };

            _logger.LogInformation("End: {MethodName} for task {TaskId}", nameof(SendTaskAlertAsync), request.EmployeeTaskId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for task {TaskId}", nameof(SendTaskAlertAsync), request.EmployeeTaskId);
            throw;
        }
    }

    public async Task<BulkEmailResponseDto> SendBulkDailySummariesAsync(BulkDailySummariesDto request)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName}", nameof(SendBulkDailySummariesAsync));

            var allEmployees = await _userRepository.GetAllAsync();
            var onboardingEmployees = allEmployees.Where(e => e.Status == Domain.Enums.EmployeeStatus.Onboarding).ToList();

            if (request.DepartmentId.HasValue)
            {
                onboardingEmployees = onboardingEmployees.Where(e => e.DepartmentId == request.DepartmentId.Value).ToList();
            }

            var results = new List<EmailResultDto>();
            var totalSent = 0;
            var totalFailed = 0;

            foreach (var employee in onboardingEmployees)
            {
                try
                {
                    var dailySummaryRequest = new DailySummaryEmailDto
                    {
                        EmployeeId = employee.Id,
                        SendToEmployee = request.SendToEmployees,
                        SendToHR = request.SendToHR,
                        IncludeCompletedTasks = request.IncludeCompletedTasks,
                        IncludePendingTasks = request.IncludePendingTasks,
                        IncludeOverdueTasks = request.IncludeOverdueTasks
                    };

                    var emailResult = await SendDailySummaryAsync(dailySummaryRequest);
                    results.Add(new EmailResultDto
                    {
                        EmployeeId = employee.Id,
                        EmployeeEmail = employee.Email,
                        Status = emailResult.Status,
                        MessageId = emailResult.MessageId
                    });
                    totalSent++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error sending daily summary for employee {EmployeeId}", employee.Id);
                    results.Add(new EmailResultDto
                    {
                        EmployeeId = employee.Id,
                        EmployeeEmail = employee.Email,
                        Status = "Failed",
                        ErrorMessage = ex.Message
                    });
                    totalFailed++;
                }
            }

            var result = new BulkEmailResponseDto
            {
                TotalSent = totalSent,
                TotalFailed = totalFailed,
                SentAt = DateTime.UtcNow,
                Results = results
            };

            _logger.LogInformation("End: {MethodName} - Sent: {Sent}, Failed: {Failed}", 
                nameof(SendBulkDailySummariesAsync), totalSent, totalFailed);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName}", nameof(SendBulkDailySummariesAsync));
            throw;
        }
    }
}


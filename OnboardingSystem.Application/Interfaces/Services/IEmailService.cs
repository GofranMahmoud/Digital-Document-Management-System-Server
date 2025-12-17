using OnboardingSystem.Application.DTOs.Email;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface IEmailService
{
    Task<EmailResponseDto> SendEmailAsync(SendEmailDto request);
    Task<EmailResponseDto> SendDailySummaryAsync(DailySummaryEmailDto request);
    Task<EmailResponseDto> SendTaskAlertAsync(TaskAlertEmailDto request);
    Task<BulkEmailResponseDto> SendBulkDailySummariesAsync(BulkDailySummariesDto request);
}


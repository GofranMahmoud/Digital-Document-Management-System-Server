using OnboardingSystem.Application.DTOs.PdfGeneration;

namespace OnboardingSystem.Application.Interfaces.Services;

public interface IPdfGenerationService
{
    Task<PdfGenerationResponseDto> GenerateOnboardingSummaryAsync(GenerateOnboardingSummaryDto request);
    Task<(byte[] fileBytes, string fileName)> GetGeneratedPdfAsync(string pdfId);
}


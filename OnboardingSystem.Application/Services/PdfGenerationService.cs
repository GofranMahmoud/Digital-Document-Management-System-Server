using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using OnboardingSystem.Application.DTOs.PdfGeneration;
using OnboardingSystem.Application.Interfaces.Repositories;
using OnboardingSystem.Application.Interfaces.Services;
using PdfSharp.Pdf;
using PdfSharp.Drawing;

namespace OnboardingSystem.Application.Services;

public class PdfGenerationService(IUserRepository _userRepository,
                                  IEmployeeTaskRepository _employeeTaskRepository,
                                  IDocumentRepository _documentRepository,
                                  IConfiguration _configuration,
                                  ILogger<PdfGenerationService> _logger) : IPdfGenerationService
{
    public async Task<PdfGenerationResponseDto> GenerateOnboardingSummaryAsync(GenerateOnboardingSummaryDto request)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for employee {EmployeeId}", nameof(GenerateOnboardingSummaryAsync), request.EmployeeId);

            var employee = await _userRepository.GetByIdAsync(request.EmployeeId);
            if (employee == null || employee.RoleId != 2)
            {
                throw new KeyNotFoundException($"Employee with id {request.EmployeeId} not found.");
            }

            var tasks = await _employeeTaskRepository.GetByEmployeeIdAsync(request.EmployeeId);

            var document = new PdfDocument();
            var page = document.AddPage();
            var gfx = XGraphics.FromPdfPage(page);

            var titleFont = new XFont("Arial", 18, XFontStyleEx.Bold);
            var boldFont = new XFont("Arial", 14, XFontStyleEx.Bold);
            var font = new XFont("Arial", 12, XFontStyleEx.Regular);

            double yPosition = 40;
            const double lineHeight = 20;
            const double margin = 40;
            const double pageHeight = 800;

            gfx.DrawString("Employee Onboarding Summary", titleFont, XBrushes.Black, 
                new XRect(margin, yPosition, page.Width - 2 * margin, lineHeight), 
                XStringFormats.TopLeft);
            yPosition += 40;

            gfx.DrawString("Employee Information", boldFont, XBrushes.Black, 
                new XRect(margin, yPosition, page.Width - 2 * margin, lineHeight), 
                XStringFormats.TopLeft);
            yPosition += lineHeight + 5;

            gfx.DrawString($"Name: {employee.FirstName} {employee.SecondName} {employee.ThirdName} {employee.LastName}", 
                font, XBrushes.Black, 
                new XRect(margin, yPosition, page.Width - 2 * margin, lineHeight), 
                XStringFormats.TopLeft);
            yPosition += lineHeight;

            gfx.DrawString($"Email: {employee.Email}", font, XBrushes.Black, 
                new XRect(margin, yPosition, page.Width - 2 * margin, lineHeight), 
                XStringFormats.TopLeft);
            yPosition += lineHeight;

            gfx.DrawString($"Phone: {employee.PhoneNumber}", font, XBrushes.Black, 
                new XRect(margin, yPosition, page.Width - 2 * margin, lineHeight), 
                XStringFormats.TopLeft);
            yPosition += lineHeight;

            gfx.DrawString($"Hire Date: {employee.HireDate:yyyy-MM-dd}", font, XBrushes.Black, 
                new XRect(margin, yPosition, page.Width - 2 * margin, lineHeight), 
                XStringFormats.TopLeft);
            yPosition += lineHeight;

            gfx.DrawString($"Status: {employee.Status}", font, XBrushes.Black, 
                new XRect(margin, yPosition, page.Width - 2 * margin, lineHeight), 
                XStringFormats.TopLeft);
            yPosition += 30;

            if (request.IncludeCompletedTasks || request.IncludePendingTasks)
            {
                if (yPosition > pageHeight - 100)
                {
                    page = document.AddPage();
                    gfx = XGraphics.FromPdfPage(page);
                    yPosition = 40;
                }

                gfx.DrawString("Tasks Summary", boldFont, XBrushes.Black, 
                    new XRect(margin, yPosition, page.Width - 2 * margin, lineHeight), 
                    XStringFormats.TopLeft);
                yPosition += lineHeight + 5;

                var filteredTasks = tasks.Where(t =>
                    (request.IncludeCompletedTasks && t.Status == Domain.Enums.TaskStatus.Completed) ||
                    (request.IncludePendingTasks && (t.Status == Domain.Enums.TaskStatus.Pending || t.Status == Domain.Enums.TaskStatus.InProgress))).ToList();

                foreach (var task in filteredTasks)
                {
                    if (yPosition > pageHeight - 50)
                    {
                        page = document.AddPage();
                        gfx = XGraphics.FromPdfPage(page);
                        yPosition = 40;
                    }

                    var taskText = $"- {task.Title}: {task.Status}";
                    if (task.DueDate.HasValue)
                    {
                        taskText += $" (Due: {task.DueDate.Value:yyyy-MM-dd})";
                    }

                    gfx.DrawString(taskText, font, XBrushes.Black, 
                        new XRect(margin + 20, yPosition, page.Width - 2 * margin - 20, lineHeight), 
                        XStringFormats.TopLeft);
                    yPosition += lineHeight;
                }
            }

            var pdfId = Guid.NewGuid().ToString();
            var storagePath = _configuration["FileStorage:PdfPath"] ?? "wwwroot/generated-pdfs";
            Directory.CreateDirectory(storagePath);
            var fileName = $"onboarding_summary_{employee.Id}_{pdfId}.pdf";
            var filePath = Path.Combine(storagePath, fileName);

            document.Save(filePath);
            document.Dispose();
            gfx.Dispose();

            var result = new PdfGenerationResponseDto
            {
                PdfId = pdfId,
                FileName = fileName,
                GeneratedAt = DateTime.UtcNow,
                DownloadUrl = $"/api/PdfGeneration/download?pdfId={pdfId}"
            };

            _logger.LogInformation("End: {MethodName} for employee {EmployeeId}", nameof(GenerateOnboardingSummaryAsync), request.EmployeeId);
            return result;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for employee {EmployeeId}", nameof(GenerateOnboardingSummaryAsync), request.EmployeeId);
            throw;
        }
    }

    public async Task<(byte[] fileBytes, string fileName)> GetGeneratedPdfAsync(string pdfId)
    {
        try
        {
            _logger.LogInformation("Start: {MethodName} for pdfId {PdfId}", nameof(GetGeneratedPdfAsync), pdfId);

            var storagePath = _configuration["FileStorage:PdfPath"] ?? "wwwroot/generated-pdfs";
            var files = Directory.GetFiles(storagePath, $"*_{pdfId}.pdf");
            
            if (files.Length == 0)
            {
                throw new FileNotFoundException($"PDF with id {pdfId} not found.");
            }

            var filePath = files[0];
            var fileName = Path.GetFileName(filePath);
            var fileBytes = await File.ReadAllBytesAsync(filePath);

            _logger.LogInformation("End: {MethodName} for pdfId {PdfId}", nameof(GetGeneratedPdfAsync), pdfId);
            return (fileBytes, fileName);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error {MethodName} for pdfId {PdfId}", nameof(GetGeneratedPdfAsync), pdfId);
            throw;
        }
    }
}

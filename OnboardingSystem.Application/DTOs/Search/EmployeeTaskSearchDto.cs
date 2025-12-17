using OnboardingSystem.Domain.Enums;
using TaskStatus = OnboardingSystem.Domain.Enums.TaskStatus;

namespace OnboardingSystem.Application.DTOs.Search;

public class EmployeeTaskSearchDto
{
    public int? EmployeeId { get; set; }
    public TaskStatus? Status { get; set; }
    public int? TaskTemplateId { get; set; }
    public DateTime? DueDateFrom { get; set; }
    public DateTime? DueDateTo { get; set; }
    public bool? OverdueOnly { get; set; }
    public string? SearchTerm { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; } = "dueDate";
    public string? SortOrder { get; set; } = "asc";
}


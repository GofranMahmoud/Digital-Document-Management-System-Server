namespace OnboardingSystem.Application.DTOs.Search;

public class DocumentSearchDto
{
    public int? EmployeeTaskId { get; set; }
    public string? FileName { get; set; }
    public bool? IsCurrent { get; set; }
    public int? EmployeeId { get; set; }
    public int? TaskTemplateId { get; set; }
    public DateTime? CreatedDateFrom { get; set; }
    public DateTime? CreatedDateTo { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; } = "createdAt";
    public string? SortOrder { get; set; } = "desc";
}


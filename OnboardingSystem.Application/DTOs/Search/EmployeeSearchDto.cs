using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Application.DTOs.Search;

public class EmployeeSearchDto
{
    public string? SearchTerm { get; set; }
    public int? DepartmentId { get; set; }
    public EmployeeStatus? Status { get; set; }
    public bool? IsActive { get; set; }
    public DateOnly? HireDateFrom { get; set; }
    public DateOnly? HireDateTo { get; set; }
    public int PageNumber { get; set; } = 1;
    public int PageSize { get; set; } = 10;
    public string? SortBy { get; set; } = "lastName";
    public string? SortOrder { get; set; } = "asc";
}


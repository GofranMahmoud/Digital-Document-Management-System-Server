using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Application.DTOs.Users;

public class CreateUserDto
{
    public string FirstName { get; set; } = string.Empty;
    public string SecondName { get; set; } = string.Empty;
    public string ThirdName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public DateOnly HireDate { get; set; }
    public int? DepartmentId { get; set; }
    public int? RoleId { get; set; }
    public EmployeeStatus Status { get; set; } = EmployeeStatus.Onboarding;
    public int? CreatedBy { get; set; }
}

using OnboardingSystem.Domain.Entities.Departments;
using OnboardingSystem.Domain.Entities.EmployeeTasks;
using OnboardingSystem.Domain.Entities.Notifications;
using OnboardingSystem.Domain.Entities.Roles;
using OnboardingSystem.Domain.Enums;

namespace OnboardingSystem.Domain.Entities.Users;

public class User
{
    public int Id { get; set; }

    public string FirstName { get; set; } = null!;

    public string SecondName { get; set; } = null!;

    public string ThirdName { get; set; } = null!;

    public string LastName { get; set; } = null!;

    public string PhoneNumber { get; set; } = null!;

    public bool PhoneNumberConfirmed { get; set; }
    public string Email { get; set; } = string.Empty;

    public bool EmailConfirmed { get; set; }

    public string PasswordHash { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;

    public DateOnly HireDate { get; set; }
    public bool IsActive { get; set; } = true;

    public int? DepartmentId { get; set; }
    public Department? Department { get; set; }
    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public DateTime? LastLoginAt { get; set; }

    public bool? IsFirstLogin { get; set; } = true; 

    public int? RoleId { get; set; } 
    public Role? Role { get; set; }

    public ICollection<EmployeeTask> Tasks { get; set; } = new List<EmployeeTask>();

    public EmployeeStatus Status { get; set; } = EmployeeStatus.Onboarding;

    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}



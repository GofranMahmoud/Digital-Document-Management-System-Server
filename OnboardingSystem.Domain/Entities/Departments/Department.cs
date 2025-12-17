using OnboardingSystem.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations;

namespace OnboardingSystem.Domain.Entities.Departments;

public class Department
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ICollection<User> Employees { get; set; } = new List<User>();
}

 

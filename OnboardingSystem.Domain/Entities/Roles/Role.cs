using OnboardingSystem.Domain.Entities.Users;

namespace OnboardingSystem.Domain.Entities.Roles;

public class Role
{
    public int Id { get; set; }
    public string Name { get; set; } = null!; // HR, Employee, Admin
    public string? Description { get; set; } 

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ICollection<User> Users { get; set; } = new List<User>();
}

 
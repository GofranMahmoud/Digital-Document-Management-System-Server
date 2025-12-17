using OnboardingSystem.Domain.Entities.EmployeeTasks;
using OnboardingSystem.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations;

namespace OnboardingSystem.Domain.Entities.Documents;

public class Document
{
    public int Id { get; set; }

    public int EmployeeTaskId { get; set; }
    public EmployeeTask EmployeeTask { get; set; } = null!;

    [Required]
    [MaxLength(255)]
    public string FileName { get; set; } = string.Empty;

    [Required]
    [MaxLength(500)]
    public string FilePath { get; set; } = string.Empty;
    public bool IsCurrent { get; set; } = true;

    public int VersionNumber { get; set; } = 1;

    public DateTime? CreatedAt { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int? UpdatedBy { get; set; }

    public ICollection<DocumentComment> Comments { get; set; } = new List<DocumentComment>();
}


 
using OnboardingSystem.Domain.Entities.Users;
using System.ComponentModel.DataAnnotations;

namespace OnboardingSystem.Domain.Entities.Documents;

public partial class DocumentComment
{
    public int Id { get; set; }

    public int DocumentId { get; set; }
    public virtual Document Document { get; set; } = null!;

    [Required]
    [MaxLength(1000)]
    public string CommentText { get; set; } = string.Empty;

    public int CommentedBy { get; set; }
    public virtual User CommentedByUser { get; set; } = null!;

    public bool IsResolved { get; set; } = false;

    public DateTime? ResolvedAt { get; set; }

    public int? ResolvedBy { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}


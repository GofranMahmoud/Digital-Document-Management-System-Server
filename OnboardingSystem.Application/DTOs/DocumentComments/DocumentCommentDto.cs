namespace OnboardingSystem.Application.DTOs.DocumentComments;

public class DocumentCommentDto
{
    public int Id { get; set; }
    public int DocumentId { get; set; }
    public string CommentText { get; set; } = string.Empty;
    public int CommentedBy { get; set; }
    public string CommentedByName { get; set; } = string.Empty;
    public bool IsResolved { get; set; }
    public DateTime? ResolvedAt { get; set; }
    public int? ResolvedBy { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }
}


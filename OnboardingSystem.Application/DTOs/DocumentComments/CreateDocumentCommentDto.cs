using System.ComponentModel.DataAnnotations;

namespace OnboardingSystem.Application.DTOs.DocumentComments;

public class CreateDocumentCommentDto
{
    [Required]
    public int DocumentId { get; set; }

    [Required]
    [MaxLength(1000)]
    public string CommentText { get; set; } = string.Empty;
}


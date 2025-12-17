using System.ComponentModel.DataAnnotations;

namespace OnboardingSystem.Application.DTOs.DocumentComments;

public class UpdateDocumentCommentDto
{
    [Required]
    [MaxLength(1000)]
    public string CommentText { get; set; } = string.Empty;
}


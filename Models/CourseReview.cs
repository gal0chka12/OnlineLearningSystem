using System;

namespace OnlineLearningSystem.Models;

public partial class CourseReview
{
    public int Id { get; set; }
    public int CourseId { get; set; }
    public int UserId { get; set; }
    public string ReviewText { get; set; } = string.Empty;
    public string? Pros { get; set; }
    public string? Cons { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public virtual Course Course { get; set; } = null!;
    public virtual User User { get; set; } = null!;
}
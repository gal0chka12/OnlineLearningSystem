using System;

namespace OnlineLearningSystem.Models;

public class LessonProgress
{
    public int Id { get; set; }
    public int UserId { get; set; }
    public int LessonId { get; set; }
    public DateTime CompletedAt { get; set; }
}
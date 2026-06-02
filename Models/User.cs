using System;
using System.Collections.Generic;

namespace OnlineLearningSystem.Models;

public partial class User
{
    public int Id { get; set; }

    public string? FullName { get; set; }

    public string? Email { get; set; }

    public string? PasswordHash { get; set; }

    public int? RoleId { get; set; }

    public DateTime? CreatedAt { get; set; }

    public virtual ICollection<Course> Courses { get; set; } = new List<Course>();

    public virtual ICollection<LessonProgress> LessonProgresses { get; set; } = new List<LessonProgress>();

    public virtual ICollection<Notification> Notifications { get; set; } = new List<Notification>();

    public virtual Role? Role { get; set; }

    public virtual ICollection<SimulatorResult> SimulatorResults { get; set; } = new List<SimulatorResult>();

    public virtual ICollection<TestResult> TestResults { get; set; } = new List<TestResult>();

    public string? AvatarPath { get; set; }
}

using System;
using System.Collections.Generic;

namespace OnlineLearningSystem.Models;

public partial class Course
{
    public int Id { get; set; }

    public string? Title { get; set; }

    public string? Description { get; set; }

    public int? CreatedBy { get; set; }

    public DateTime? CreatedAt { get; set; }

    public string? Category { get; set; }

    public string? Level { get; set; }

    public double? Rating { get; set; }

    public int? StudentsCount { get; set; }

    public virtual User? CreatedByNavigation { get; set; }

    public virtual ICollection<Lesson> Lessons { get; set; } = new List<Lesson>();

    public virtual ICollection<Simulator> Simulators { get; set; } = new List<Simulator>();

    public virtual ICollection<Test> Tests { get; set; } = new List<Test>();
}

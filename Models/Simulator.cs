using System;
using System.Collections.Generic;

namespace OnlineLearningSystem.Models;

public partial class Simulator
{
    public int Id { get; set; }
    public int? CourseId { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }

    public virtual Course? Course { get; set; }
    public virtual ICollection<SimulatorResult> SimulatorResults { get; set; } = new List<SimulatorResult>();
    public virtual ICollection<SimulatorStep> SimulatorSteps { get; set; } = new List<SimulatorStep>();
}
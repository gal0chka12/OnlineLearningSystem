using System;

namespace OnlineLearningSystem.Models;

public partial class SimulatorStep
{
    public int Id { get; set; }
    public int SimulatorId { get; set; }
    public int StepNumber { get; set; }
    public string? Instruction { get; set; }
    public string Question { get; set; } = string.Empty;
    public string Options { get; set; } = string.Empty;
    public string CorrectAnswer { get; set; } = string.Empty;
    public string? Explanation { get; set; }

    public virtual Simulator Simulator { get; set; } = null!;
}
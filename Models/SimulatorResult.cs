using System;
using System.Collections.Generic;

namespace OnlineLearningSystem.Models;

public partial class SimulatorResult
{
    public int Id { get; set; }

    public int? UserId { get; set; }

    public int? SimulatorId { get; set; }

    public int? Score { get; set; }

    public DateTime? CompletedAt { get; set; }

    public virtual Simulator? Simulator { get; set; }

    public virtual User? User { get; set; }
}

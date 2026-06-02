using System.Collections.Generic;

namespace OnlineLearningSystem.ViewModels
{
    public class SimulatorViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
    }

    public class SimulatorDetailViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public string? Config { get; set; } // JSON сценария
        public List<SimulatorStepViewModel> Steps { get; set; } = new();
    }

    public class SimulatorStepViewModel
    {
        public int StepNumber { get; set; }
        public string? Instruction { get; set; }
        public string? Question { get; set; }
        public List<string> Options { get; set; } = new();
        public string? CorrectAnswer { get; set; }
        public string? Explanation { get; set; }
    }

    public class SimulatorResultViewModel
    {
        public int SimulatorId { get; set; }
        public string? SimulatorTitle { get; set; }
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public bool Passed { get; set; }
        public int CorrectSteps { get; set; }
        public int TotalSteps { get; set; }
        public List<StepResultViewModel> StepResults { get; set; } = new();
        public DateTime CompletedAt { get; set; }
    }

    public class StepResultViewModel
    {
        public int StepNumber { get; set; }
        public string? Instruction { get; set; }
        public string? Question { get; set; }
        public string? UserAnswer { get; set; }
        public string? CorrectAnswer { get; set; }
        public bool IsCorrect { get; set; }
        public string? Explanation { get; set; }
    }
}
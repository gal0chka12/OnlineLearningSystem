using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineLearningSystem.ViewModels
{
    public class SimulatorSessionViewModel
    {
        public int SimulatorId { get; set; }
        public string? SimulatorTitle { get; set; }
        public string? SimulatorDescription { get; set; }
        public int CurrentStep { get; set; }
        public int TotalSteps { get; set; }
        public SimulatorStepSessionViewModel Step { get; set; } = new();
        public List<UserAnswerViewModel> UserAnswers { get; set; } = new();
        public bool IsCompleted { get; set; }
        public SimulatorResultViewModel? Result { get; set; }
    }

    public class SimulatorStepSessionViewModel
    {
        public int StepNumber { get; set; }
        public string? Instruction { get; set; }
        public string? Question { get; set; }
        public List<string> Options { get; set; } = new();
        public string? CorrectAnswer { get; set; }
        public string? Explanation { get; set; }
    }

    public class UserAnswerViewModel
    {
        public int StepNumber { get; set; }
        public string? Answer { get; set; }
        public bool IsCorrect { get; set; }
    }

    public class SubmitAnswerViewModel
    {
        [Required]
        public int StepNumber { get; set; }
        
        [Required]
        public string? Answer { get; set; }
    }
}
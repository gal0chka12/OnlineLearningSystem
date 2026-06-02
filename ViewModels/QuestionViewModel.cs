using System.Collections.Generic;

namespace OnlineLearningSystem.ViewModels
{
    public class QuestionViewModel
    {
        public int Id { get; set; }
        public string? QuestionText { get; set; }
        public int TestId { get; set; }
        public List<AnswerViewModel> Answers { get; set; } = new();
    }

    public class AnswerViewModel
    {
        public int Id { get; set; }
        public string? AnswerText { get; set; }
        public bool IsCorrect { get; set; }
        public int QuestionId { get; set; }
    }
}
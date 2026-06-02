namespace OnlineLearningSystem.ViewModels
{
    public class TestResultViewModel
    {
        public int TestId { get; set; }
        public string? TestTitle { get; set; }
        public int Score { get; set; }
        public int MaxScore { get; set; }
        public bool Passed { get; set; }
        public int CorrectAnswers { get; set; }
        public int TotalQuestions { get; set; }
        public List<QuestionResultViewModel> QuestionResults { get; set; } = new();
    }

    public class QuestionResultViewModel
    {
        public string? QuestionText { get; set; }
        public bool IsCorrect { get; set; }
        public string? UserAnswer { get; set; }
        public string? CorrectAnswer { get; set; }
    }
}
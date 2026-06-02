using System.Collections.Generic;

namespace OnlineLearningSystem.ViewModels
{
    public class TestDetailViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public List<TestQuestionViewModel> Questions { get; set; } = new();
        public int TotalQuestions => Questions.Count;
    }

    public class TestQuestionViewModel
    {
        public int Id { get; set; }
        public string? QuestionText { get; set; }
        public List<TestAnswerViewModel> Answers { get; set; } = new();
        public string? SelectedAnswer { get; set; } // Для хранения выбранного ответа (при отправке)
        public List<string> SelectedAnswers { get; set; } = new(); // Для множественного выбора
    }

    public class TestAnswerViewModel
    {
        public int Id { get; set; }
        public string? AnswerText { get; set; }
        public bool IsCorrect { get; set; } // Будет использоваться только при подсчете
    }
}
using System.Collections.Generic;

namespace OnlineLearningSystem.ViewModels
{
    public class CourseDetailViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? AuthorName { get; set; }
        public DateTime? CreatedAt { get; set; }
        public List<LessonItemViewModel> Lessons { get; set; } = new();
        public List<TestItemViewModel> Tests { get; set; } = new();
    }

    public class LessonItemViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public bool IsCompleted { get; set; } // Для отслеживания прогресса (добавим позже)
    }

    public class TestItemViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public int QuestionsCount { get; set; }
        public bool IsCompleted { get; set; } // Для отслеживания прогресса
        public int? LastScore { get; set; } // Последний результат
    }
}
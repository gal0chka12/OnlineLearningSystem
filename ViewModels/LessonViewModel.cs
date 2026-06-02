namespace OnlineLearningSystem.ViewModels
{
    public class LessonViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? VideoUrl { get; set; }
        public string? VideoFileName { get; set; } // Имя загруженного файла
        public bool HasLocalVideo { get; set; } // Есть ли локальное видео
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
    }
}


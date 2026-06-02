namespace OnlineLearningSystem.ViewModels
{
    public class LessonDetailViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Content { get; set; }
        public string? VideoUrl { get; set; }
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public bool HasPreviousLesson { get; set; }
        public bool HasNextLesson { get; set; }
        public int? PreviousLessonId { get; set; }
        public int? NextLessonId { get; set; }
    }
}
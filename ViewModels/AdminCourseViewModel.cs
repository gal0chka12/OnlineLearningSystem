namespace OnlineLearningSystem.ViewModels
{
    public class AdminCourseViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? AuthorName { get; set; }
        public int LessonsCount { get; set; }
        public int TestsCount { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
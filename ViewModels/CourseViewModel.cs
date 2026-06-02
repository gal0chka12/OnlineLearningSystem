namespace OnlineLearningSystem.ViewModels
{
    public class CourseViewModel
    {
        public int Id { get; set; }
        public string? Title { get; set; }
        public string? Description { get; set; }
        public string? Category { get; set; }
        public string? Level { get; set; }
        public double? Rating { get; set; }
        public int StudentsCount { get; set; }
        public int LessonsCount { get; set; }
        public int TestsCount { get; set; }
        public string? AuthorName { get; set; }
        public DateTime? CreatedAt { get; set; }
    }
}
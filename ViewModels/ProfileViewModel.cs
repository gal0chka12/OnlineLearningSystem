using System.Collections.Generic;

namespace OnlineLearningSystem.ViewModels
{
    public class ProfileViewModel
    {
        public int Id { get; set; }
        public string? FullName { get; set; }
        public string? Email { get; set; }
        public string? RoleName { get; set; }
        public string? AvatarPath { get; set; }
        public DateTime? RegisteredAt { get; set; }
        public List<CourseProgressViewModel> CourseProgress { get; set; } = new();
        public List<TestHistoryViewModel> TestHistory { get; set; } = new();
    }

    public class CourseProgressViewModel
    {
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public int TotalLessons { get; set; }
        public int CompletedLessons { get; set; }
        public int TotalTests { get; set; }
        public int CompletedTests { get; set; }
        public int ProgressPercentage => TotalLessons > 0 ? (CompletedLessons * 100 / TotalLessons) : 0;
        public DateTime? LastActivity { get; set; }
    }

    public class TestHistoryViewModel
    {
        public int TestId { get; set; }
        public string? TestTitle { get; set; }
        public string? CourseTitle { get; set; }
        public int Score { get; set; }
        public bool Passed { get; set; }
        public DateTime? CompletedAt { get; set; }
        public int AttemptNumber { get; set; }
    }
}
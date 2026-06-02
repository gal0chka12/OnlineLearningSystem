using System.Collections.Generic;

namespace OnlineLearningSystem.ViewModels
{
    public class AnalyticsViewModel
    {
        // Общая статистика
        public int TotalUsers { get; set; }
        public int TotalCourses { get; set; }
        public int TotalLessons { get; set; }
        public int TotalTests { get; set; }
        public int TotalTestAttempts { get; set; }
        
        // Статистика по пользователям
        public int ActiveUsersToday { get; set; }
        public int ActiveUsersThisWeek { get; set; }
        public int NewUsersThisMonth { get; set; }
        
        // Статистика по тестам
        public double AverageTestScore { get; set; }
        public int TestsPassed { get; set; }
        public int TestsFailed { get; set; }
        
        // Детальные данные
        public List<CourseStatsViewModel> CourseStats { get; set; } = new();
        public List<UserActivityViewModel> RecentActivity { get; set; } = new();
        public List<TestPerformanceViewModel> TopTests { get; set; } = new();
    }

    public class CourseStatsViewModel
    {
        public string? CourseTitle { get; set; }
        public int EnrolledUsers { get; set; }
        public int CompletedUsers { get; set; }
        public double CompletionRate { get; set; }
        public int TotalLessons { get; set; }
        public int TotalTests { get; set; }
    }

    public class UserActivityViewModel
    {
        public string? UserName { get; set; }
        public string? ActivityType { get; set; }
        public string? ActivityName { get; set; }
        public DateTime? ActivityDate { get; set; }
    }

    public class TestPerformanceViewModel
    {
        public string? TestTitle { get; set; }
        public string? CourseTitle { get; set; }
        public int Attempts { get; set; }
        public double AverageScore { get; set; }
        public int PassedCount { get; set; }
        public double PassRate { get; set; }
    }
}
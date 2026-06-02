using System;
using System.Collections.Generic;

namespace OnlineLearningSystem.ViewModels
{
    public class CourseStatisticsViewModel
    {
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public DateTime? FirstActivity { get; set; }
        public DateTime? LastActivity { get; set; }
        public int TotalLessons { get; set; }
        public int CompletedLessons { get; set; }
        public double LessonsProgress => TotalLessons > 0 ? (double)CompletedLessons / TotalLessons * 100 : 0;
        
        public int TotalTests { get; set; }
        public int CompletedTests { get; set; }
        public double TestsProgress => TotalTests > 0 ? (double)CompletedTests / TotalTests * 100 : 0;
        
        public double AverageTestScore { get; set; }
        public int BestScore { get; set; }
        public int TotalTimeSpentMinutes { get; set; }
        
        public List<LessonStatisticViewModel> Lessons { get; set; } = new();
        public List<TestStatisticViewModel> Tests { get; set; } = new();
    }

    public class LessonStatisticViewModel
    {
        public int LessonId { get; set; }
        public string? LessonTitle { get; set; }
        public DateTime? CompletedAt { get; set; }
        public bool IsCompleted { get; set; }
    }

    public class TestStatisticViewModel
    {
        public int TestId { get; set; }
        public string? TestTitle { get; set; }
        public int Attempts { get; set; }
        public int BestScore { get; set; }
        public int LastScore { get; set; }
        public DateTime? LastAttempt { get; set; }
        public bool Passed { get; set; }
    }
}
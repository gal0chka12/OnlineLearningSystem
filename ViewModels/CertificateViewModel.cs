using System;

namespace OnlineLearningSystem.ViewModels
{
    public class CertificateViewModel
    {
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public string? UserName { get; set; }
        public DateTime CompletionDate { get; set; }
        public int TotalLessons { get; set; }
        public int CompletedLessons { get; set; }
        public double AverageScore { get; set; }
        public string? CertificateNumber { get; set; }
    }
}
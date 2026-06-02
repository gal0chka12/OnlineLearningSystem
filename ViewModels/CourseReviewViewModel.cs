using System;
using System.Collections.Generic;

namespace OnlineLearningSystem.ViewModels
{
    public class CourseReviewViewModel
    {
        public int CourseId { get; set; }
        public string? CourseTitle { get; set; }
        public double AverageRating { get; set; }
        public int TotalRatings { get; set; }
        public Dictionary<int, int> RatingDistribution { get; set; } = new();
        public List<ReviewViewModel> Reviews { get; set; } = new();
        public UserRatingViewModel? UserRating { get; set; }
    }

    public class ReviewViewModel
    {
        public int Id { get; set; }
        public string? UserName { get; set; }
        public string? UserAvatar { get; set; }
        public int Rating { get; set; }
        public string? ReviewText { get; set; }
        public string? Pros { get; set; }
        public string? Cons { get; set; }
        public DateTime CreatedAt { get; set; }
        public bool CanEdit { get; set; }
    }

    public class UserRatingViewModel
    {
        public int Rating { get; set; }
        public bool HasRated { get; set; }
    }
}
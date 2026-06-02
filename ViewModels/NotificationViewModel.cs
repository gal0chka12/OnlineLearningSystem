using System;

namespace OnlineLearningSystem.ViewModels
{
    public class NotificationViewModel
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Type { get; set; } = "Info";
        public bool IsRead { get; set; }
        public DateTime CreatedAt { get; set; }
        public string? Link { get; set; }
        public string TimeAgo => GetTimeAgo(CreatedAt);
        
        private string GetTimeAgo(DateTime date)
        {
            var diff = DateTime.Now - date;
            if (diff.TotalMinutes < 1)
                return "только что";
            if (diff.TotalMinutes < 60)
                return $"{(int)diff.TotalMinutes} мин. назад";
            if (diff.TotalHours < 24)
                return $"{(int)diff.TotalHours} ч. назад";
            if (diff.TotalDays < 7)
                return $"{(int)diff.TotalDays} дн. назад";
            return date.ToString("dd.MM.yyyy");
        }
    }
}
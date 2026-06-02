using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineLearningSystem.Services
{
    public class NotificationService
    {
        private readonly OnlineLearningSystemContext _context;

        public NotificationService(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        // Создать уведомление для пользователя
        public async Task CreateNotificationAsync(int userId, string title, string message, string type = "Info", string? link = null)
        {
            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                CreatedAt = DateTime.Now,
                Link = link
            };

            _context.Notifications.Add(notification);
            await _context.SaveChangesAsync();
        }

        // Создать уведомление для нескольких пользователей
        public async Task CreateNotificationsAsync(List<int> userIds, string title, string message, string type = "Info", string? link = null)
        {
            var notifications = userIds.Select(userId => new Notification
            {
                UserId = userId,
                Title = title,
                Message = message,
                Type = type,
                CreatedAt = DateTime.Now,
                Link = link
            }).ToList();

            _context.Notifications.AddRange(notifications);
            await _context.SaveChangesAsync();
        }

        // Получить непрочитанные уведомления пользователя
        public async Task<List<Notification>> GetUnreadNotificationsAsync(int userId)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .OrderByDescending(n => n.CreatedAt)
                .ToListAsync();
        }

        // Получить все уведомления пользователя
        public async Task<List<Notification>> GetUserNotificationsAsync(int userId, int count = 20)
        {
            return await _context.Notifications
                .Where(n => n.UserId == userId)
                .OrderByDescending(n => n.CreatedAt)
                .Take(count)
                .ToListAsync();
        }

        // Отметить уведомление как прочитанное
        public async Task MarkAsReadAsync(int notificationId)
        {
            var notification = await _context.Notifications.FindAsync(notificationId);
            if (notification != null)
            {
                notification.IsRead = true;
                await _context.SaveChangesAsync();
            }
        }

        // Отметить все уведомления пользователя как прочитанные
        public async Task MarkAllAsReadAsync(int userId)
        {
            var notifications = await _context.Notifications
                .Where(n => n.UserId == userId && !n.IsRead)
                .ToListAsync();

            foreach (var notification in notifications)
            {
                notification.IsRead = true;
            }

            await _context.SaveChangesAsync();
        }

        // Получить количество непрочитанных уведомлений
        public async Task<int> GetUnreadCountAsync(int userId)
        {
            return await _context.Notifications
                .CountAsync(n => n.UserId == userId && !n.IsRead);
        }

        // Автоматическое создание уведомлений при событиях
        public async Task NotifyTestCompletedAsync(int userId, int testId, string testTitle, int score, bool passed)
        {
            var title = passed ? "Тест пройден!" : "Тест не пройден";
            var message = passed 
                ? $"Вы успешно прошли тест \"{testTitle}\" с результатом {score}%"
                : $"Тест \"{testTitle}\" не пройден. Ваш результат: {score}%. Попробуйте еще раз.";
            var type = passed ? "Success" : "Danger";
            var link = $"/Tests/{testId}";

            await CreateNotificationAsync(userId, title, message, type, link);
        }

        public async Task NotifyNewCourseAsync(int userId, int courseId, string courseTitle)
        {
            var title = "Новый курс доступен";
            var message = $"Для вас открыт новый курс: \"{courseTitle}\"";
            var link = $"/Courses/{courseId}";

            await CreateNotificationAsync(userId, title, message, "Info", link);
        }

        public async Task NotifyCourseCompletedAsync(int userId, int courseId, string courseTitle)
        {
            var title = "Курс завершен!";
            var message = $"Поздравляем! Вы полностью прошли курс \"{courseTitle}\"";
            var link = $"/Courses/{courseId}";

            await CreateNotificationAsync(userId, title, message, "Success", link);
        }
    }
}
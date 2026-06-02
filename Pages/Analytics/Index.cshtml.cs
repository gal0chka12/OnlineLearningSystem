using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using System;

namespace OnlineLearningSystem.Pages.Analytics
{
    [Authorize(Roles = "analyst, admin")]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public AnalyticsViewModel Analytics { get; set; } = new();

        public async Task OnGetAsync()
        {
            try
            {
                // Базовая статистика (простые подсчеты)
                Analytics.TotalUsers = await _context.Users.CountAsync();
                Analytics.TotalCourses = await _context.Courses.CountAsync();
                Analytics.TotalLessons = await _context.Lessons.CountAsync();
                Analytics.TotalTests = await _context.Tests.CountAsync();
                Analytics.TotalTestAttempts = await _context.TestResults.CountAsync();

                // Активные пользователи
                var today = DateTime.Today;
                var weekAgo = today.AddDays(-7);

                // По урокам
                var activeTodayLessons = await _context.LessonProgress
                    .Where(lp => lp.CompletedAt >= today)
                    .Select(lp => lp.UserId)
                    .Distinct()
                    .CountAsync();

                var activeWeekLessons = await _context.LessonProgress
                    .Where(lp => lp.CompletedAt >= weekAgo)
                    .Select(lp => lp.UserId)
                    .Distinct()
                    .CountAsync();

                // По тестам
                var activeTodayTests = await _context.TestResults
                    .Where(tr => tr.CompletedAt >= today)
                    .Select(tr => tr.UserId)
                    .Distinct()
                    .CountAsync();

                var activeWeekTests = await _context.TestResults
                    .Where(tr => tr.CompletedAt >= weekAgo)
                    .Select(tr => tr.UserId)
                    .Distinct()
                    .CountAsync();

                Analytics.ActiveUsersToday = activeTodayLessons + activeTodayTests;
                Analytics.ActiveUsersThisWeek = activeWeekLessons + activeWeekTests;

                
                // Статистика тестов
                var testResults = await _context.TestResults.ToListAsync();
                if (testResults.Any())
                {
                    Analytics.AverageTestScore = testResults.Average(tr => tr.Score ?? 0);
                    Analytics.TestsPassed = testResults.Count(tr => tr.Passed == true);
                    Analytics.TestsFailed = testResults.Count(tr => tr.Passed == false);
                }

                // Статистика по курсам (упрощенно)
                var courses = await _context.Courses.ToListAsync();
                foreach (var course in courses)
                {
                    Analytics.CourseStats.Add(new CourseStatsViewModel
                    {
                        CourseTitle = course.Title,
                        EnrolledUsers = 0,
                        CompletedUsers = 0,
                        CompletionRate = 0,
                        TotalLessons = await _context.Lessons.CountAsync(l => l.CourseId == course.Id),
                        TotalTests = await _context.Tests.CountAsync(t => t.CourseId == course.Id)
                    });
                }

                // Недавняя активность
                var recentActivity = new List<UserActivityViewModel>();
                
                // Последние результаты тестов
                var recentTestResults = await _context.TestResults
                    .OrderByDescending(tr => tr.CompletedAt)
                    .Take(5)
                    .ToListAsync();

                foreach (var test in recentTestResults)
                {
                    var user = await _context.Users.FindAsync(test.UserId);
                    var testInfo = await _context.Tests.FindAsync(test.TestId);
                    
                    recentActivity.Add(new UserActivityViewModel
                    {
                        UserName = user?.FullName ?? user?.Email ?? "Неизвестно",
                        ActivityType = "Тест",
                        ActivityName = testInfo?.Title ?? "Неизвестный тест",
                        ActivityDate = test.CompletedAt
                    });
                }

                // Последние просмотры уроков (используем другое имя переменной)
                var recentLessonProgress = await _context.LessonProgress
                    .OrderByDescending(lp => lp.CompletedAt)
                    .Take(5)
                    .ToListAsync();

                foreach (var progress in recentLessonProgress)
                {
                    var user = await _context.Users.FindAsync(progress.UserId);
                    var lesson = await _context.Lessons.FindAsync(progress.LessonId);
                    
                    recentActivity.Add(new UserActivityViewModel
                    {
                        UserName = user?.FullName ?? user?.Email ?? "Неизвестно",
                        ActivityType = "Урок",
                        ActivityName = lesson?.Title ?? "Неизвестный урок",
                        ActivityDate = progress.CompletedAt
                    });
                }

                // Сортируем и берем топ-5
                Analytics.RecentActivity = recentActivity
                    .OrderByDescending(a => a.ActivityDate)
                    .Take(5)
                    .ToList();

                // Популярные тесты
                Analytics.TopTests = await _context.TestResults
                    .Include(tr => tr.Test)
                    .Where(tr => tr.Test != null)
                    .GroupBy(tr => tr.TestId)
                    .Select(g => new TestPerformanceViewModel
                    {
                        TestTitle = g.First().Test != null ? g.First().Test.Title : "Неизвестно",
                        CourseTitle = g.First().Test != null && g.First().Test.Course != null ? g.First().Test.Course.Title : "Неизвестно",
                        Attempts = g.Count(),
                        AverageScore = g.Average(tr => tr.Score ?? 0),
                        PassedCount = g.Count(tr => tr.Passed == true),
                        PassRate = g.Count() > 0 ? (double)g.Count(tr => tr.Passed == true) / g.Count() * 100 : 0
                    })
                    .OrderByDescending(t => t.Attempts)
                    .Take(5)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                // Логируем ошибку
                Console.WriteLine($"Ошибка в аналитике: {ex.Message}");
                Console.WriteLine($"Стек: {ex.StackTrace}");
                
                // Если ошибка - показываем пустые данные
                Analytics.CourseStats = new List<CourseStatsViewModel>();
                Analytics.RecentActivity = new List<UserActivityViewModel>();
                Analytics.TopTests = new List<TestPerformanceViewModel>();
            }
        }
    }
}
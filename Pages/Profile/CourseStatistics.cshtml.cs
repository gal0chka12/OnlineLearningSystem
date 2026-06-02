using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using System.Security.Claims;

namespace OnlineLearningSystem.Pages.Profile
{
    [Authorize]
    public class CourseStatisticsModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public CourseStatisticsModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public CourseStatisticsViewModel Statistics { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int courseId)
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                return NotFound();
            }

            var course = await _context.Courses
                .Include(c => c.Lessons)
                .Include(c => c.Tests)
                    .ThenInclude(t => t.Questions)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
            {
                return NotFound();
            }

            // Основная информация
            Statistics.CourseId = course.Id;
            Statistics.CourseTitle = course.Title;
            Statistics.TotalLessons = course.Lessons?.Count ?? 0;
            Statistics.TotalTests = course.Tests?.Count ?? 0;

            // Получаем ID уроков этого курса
            var lessonIds = course.Lessons?.Select(l => l.Id).ToList() ?? new List<int>();

            // Статистика по урокам - исправлено
            var completedLessonsList = await _context.LessonProgress
                .Where(lp => lp.UserId == user.Id && lessonIds.Contains(lp.LessonId))
                .ToListAsync();

            Statistics.CompletedLessons = completedLessonsList.Count;
    
            if (completedLessonsList.Any())
            {
                Statistics.FirstActivity = completedLessonsList.Min(lp => lp.CompletedAt);
                Statistics.LastActivity = completedLessonsList.Max(lp => lp.CompletedAt);
            }

            // Детали по каждому уроку
            foreach (var lesson in course.Lessons ?? new List<Lesson>())
            {
                var progress = completedLessonsList.FirstOrDefault(lp => lp.LessonId == lesson.Id);
                Statistics.Lessons.Add(new LessonStatisticViewModel
                {
                    LessonId = lesson.Id,
                    LessonTitle = lesson.Title,
                    CompletedAt = progress?.CompletedAt,
                    IsCompleted = progress != null
                });
            }

            // Статистика по тестам
            var testResults = await _context.TestResults
                .Where(tr => tr.UserId == user.Id && tr.Test != null && tr.Test.CourseId == courseId)
                .Include(tr => tr.Test)
                .ToListAsync();

            var completedTests = testResults
                .GroupBy(tr => tr.TestId)
                .Select(g => new { TestId = g.Key, Results = g.ToList() });

            Statistics.CompletedTests = completedTests.Count();

            foreach (var test in course.Tests ?? new List<Test>())
            {
                var testGroup = testResults.Where(tr => tr.TestId == test.Id).ToList();
        
                Statistics.Tests.Add(new TestStatisticViewModel
                {
                    TestId = test.Id,
                    TestTitle = test.Title,
                    Attempts = testGroup.Count,
                    BestScore = testGroup.Any() ? testGroup.Max(tr => tr.Score ?? 0) : 0,
                    LastScore = testGroup.Any() ? testGroup.OrderByDescending(tr => tr.CompletedAt).First().Score ?? 0 : 0,
                    LastAttempt = testGroup.Any() ? testGroup.Max(tr => tr.CompletedAt) : null,
                    Passed = testGroup.Any(tr => tr.Passed == true)
                });
            }

            if (testResults.Any())
            {
                Statistics.AverageTestScore = testResults.Average(tr => tr.Score ?? 0);
                Statistics.BestScore = testResults.Max(tr => tr.Score ?? 0);
            }

            return Page();
        }       
    }
}
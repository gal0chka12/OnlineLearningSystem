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
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public ProfileViewModel Profile { get; set; } = new();

        public async Task<IActionResult> OnGetAsync()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            
            if (string.IsNullOrEmpty(userEmail))
            {
                return NotFound();
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                return NotFound();
            }

            // Основная информация
            Profile.Id = user.Id;
            Profile.FullName = user.FullName;
            Profile.Email = user.Email;
            Profile.RoleName = user.Role?.RoleName ?? "Не назначена";
            Profile.RegisteredAt = user.CreatedAt;
            Profile.AvatarPath = user.AvatarPath;

            // Прогресс по курсам
            var courses = await _context.Courses
                .Include(c => c.Lessons)
                .ToListAsync();

            foreach (var course in courses)
            {
                // Получаем ID уроков этого курса
                var lessonIds = course.Lessons?.Select(l => l.Id).ToList() ?? new List<int>();
    
                // Считаем пройденные уроки
                var completedLessons = await _context.LessonProgress
                    .CountAsync(lp => lp.UserId == user.Id && lessonIds.Contains(lp.LessonId));

                // Последняя активность
                var lastActivity = await _context.LessonProgress
                    .Where(lp => lp.UserId == user.Id && lessonIds.Contains(lp.LessonId))
                    .OrderByDescending(lp => lp.CompletedAt)
                    .Select(lp => (DateTime?)lp.CompletedAt)
                    .FirstOrDefaultAsync();

                Profile.CourseProgress.Add(new CourseProgressViewModel
                {
                    CourseId = course.Id,
                    CourseTitle = course.Title,
                    TotalLessons = course.Lessons?.Count ?? 0,
                    CompletedLessons = completedLessons,
                    TotalTests = course.Tests?.Count ?? 0,
                    CompletedTests = 0, // Пока не считаем
                    LastActivity = lastActivity
                });
            }

            // История тестов
            Profile.TestHistory = await _context.TestResults
                .Where(tr => tr.UserId == user.Id)
                .Include(tr => tr.Test)
                    .ThenInclude(t => t != null ? t.Course : null)
                .OrderByDescending(tr => tr.CompletedAt)
                .Select(tr => new TestHistoryViewModel
                {
                    TestId = tr.TestId ?? 0,
                    TestTitle = tr.Test != null ? tr.Test.Title : "Неизвестный тест",
                    CourseTitle = tr.Test != null && tr.Test.Course != null ? tr.Test.Course.Title : "Неизвестный курс",
                    Score = tr.Score ?? 0,
                    Passed = tr.Passed ?? false,
                    CompletedAt = tr.CompletedAt,
                    AttemptNumber = tr.AttemptNumber ?? 1
                })
                .ToListAsync();

            return Page();
        }
    }
}
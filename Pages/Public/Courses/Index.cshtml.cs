using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using System.Security.Claims;
using OnlineLearningSystem.Utilities;

namespace OnlineLearningSystem.Pages.Public.Courses
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public CourseDetailViewModel Course { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            // Проверка доступа для разных ролей
            if (User.IsInRole("manager"))
            {
                return RedirectToPage("/AccessDenied");
            }
            
            if (!RoleHelper.CanLearn(User))
            {
                return RedirectToPage("/AccessDenied");
            }

            var course = await _context.Courses
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.Lessons)
                .Include(c => c.Tests)
                    .ThenInclude(t => t.Questions)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (course == null)
            {
                return NotFound();
            }

            // Увеличиваем счетчик студентов при первом посещении
            //await IncrementStudentCountAsync(id);

            // Получаем ID текущего пользователя
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            int currentUserId = 0;
            
            if (!string.IsNullOrEmpty(userEmail))
            {
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
                currentUserId = user?.Id ?? 0;
            }

            // Заполняем модель курса
            Course.Id = course.Id;
            Course.Title = course.Title;
            Course.Description = course.Description;
            Course.AuthorName = course.CreatedByNavigation?.FullName ?? "Не указан";
            Course.CreatedAt = course.CreatedAt;

            // Заполняем уроки
            foreach (var lesson in course.Lessons.OrderBy(l => l.Id))
            {
                Course.Lessons.Add(new LessonItemViewModel
                {
                    Id = lesson.Id,
                    Title = lesson.Title ?? "Без названия",
                    IsCompleted = false
                });
            }

            // Заполняем тесты с результатами
            foreach (var test in course.Tests)
            {
                var testItem = new TestItemViewModel
                {
                    Id = test.Id,
                    Title = test.Title ?? "Без названия",
                    QuestionsCount = test.Questions?.Count ?? 0,
                    IsCompleted = false,
                    LastScore = null
                };

                if (currentUserId > 0)
                {
                    var lastResult = await _context.TestResults
                        .Where(tr => tr.TestId == test.Id && tr.UserId == currentUserId)
                        .OrderByDescending(tr => tr.CompletedAt)
                        .FirstOrDefaultAsync();

                    if (lastResult != null)
                    {
                        testItem.IsCompleted = lastResult.Passed ?? false;
                        testItem.LastScore = lastResult.Score;
                    }
                }

                Course.Tests.Add(testItem);
            }

            return Page();
        }

        private async Task IncrementStudentCountAsync(int courseId)
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            if (string.IsNullOrEmpty(userEmail))
                return;

            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            if (user == null)
                return;

            // Проверяем, посещал ли пользователь этот курс раньше
            var hasVisited = await _context.LessonProgress
                .AnyAsync(lp => lp.UserId == user.Id && 
                    _context.Lessons.Any(l => l.Id == lp.LessonId && l.CourseId == courseId));

            // Если пользователь еще не посещал курс, увеличиваем счетчик
            if (!hasVisited)
            {
                var course = await _context.Courses.FindAsync(courseId);
                if (course != null)
                {
                    course.StudentsCount = (course.StudentsCount ?? 0) + 1;
                    await _context.SaveChangesAsync();
                }
            }
        }
    }
}
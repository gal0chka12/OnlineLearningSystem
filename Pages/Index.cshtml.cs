using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using System.Security.Claims;

namespace OnlineLearningSystem.Pages
{
    [Authorize] // Только для авторизованных пользователей
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public List<CourseViewModel> Courses { get; set; } = new();
        
        public string UserRole { get; set; } = string.Empty;

        public async Task OnGetAsync()
        {
            // Получаем роль текущего пользователя
            UserRole = User.FindFirst(ClaimTypes.Role)?.Value ?? "Обучающийся";

            // Загружаем курсы с уроками, тестами и автором
            var courses = await _context.Courses
                .Include(c => c.Lessons)
                .Include(c => c.Tests)
                .Include(c => c.CreatedByNavigation)  // Подгружаем автора
                .OrderByDescending(c => c.CreatedAt)
                .Select(c => new CourseViewModel
                {
                    Id = c.Id,
                    Title = c.Title,
                    Description = c.Description,
                    LessonsCount = c.Lessons.Count,
                    TestsCount = c.Tests.Count,
                    AuthorName = c.CreatedByNavigation != null ? c.CreatedByNavigation.FullName : "Не указан",
                    CreatedAt = c.CreatedAt
                })
                .ToListAsync();

            Courses = courses;
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using System.Security.Claims;

namespace OnlineLearningSystem.Pages.Admin.Courses
{
    [Authorize(Roles = "admin,manager,teacher")]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public List<AdminCourseViewModel> Courses { get; set; } = new();

        public async Task OnGetAsync()
        {
            // Получаем текущего пользователя
            var currentUserEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == currentUserEmail);

            // Сначала получаем все курсы
            var allCourses = await _context.Courses
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.Lessons)
                .Include(c => c.Tests)
                .OrderByDescending(c => c.CreatedAt)
                .ToListAsync();

            // Фильтруем для преподавателей
            List<Course> filteredCourses;
            if (User.IsInRole("teacher") && currentUser != null)
            {
                filteredCourses = allCourses.Where(c => c.CreatedBy == currentUser.Id).ToList();
            }
            else
            {
                filteredCourses = allCourses;
            }

            // Преобразуем в ViewModel
            Courses = new List<AdminCourseViewModel>();
            foreach (var c in filteredCourses)
            {
                var courseVM = new AdminCourseViewModel
                {
                    Id = c.Id,
                    Title = c.Title ?? "Без названия",
                    Description = c.Description,
                    LessonsCount = c.Lessons?.Count ?? 0,
                    TestsCount = c.Tests?.Count ?? 0,
                    CreatedAt = c.CreatedAt
                };

                // Безопасно получаем имя автора
                if (c.CreatedByNavigation != null)
                {
                    courseVM.AuthorName = c.CreatedByNavigation.FullName ?? "Не указан";
                }
                else
                {
                    courseVM.AuthorName = "Не указан";
                }

                Courses.Add(courseVM);
            }
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            try
            {
                // Загружаем курс со всеми связанными данными
                var course = await _context.Courses
                    .Include(c => c.Lessons)
                    .Include(c => c.Tests)
                        .ThenInclude(t => t.Questions)
                            .ThenInclude(q => q.Answers)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (course == null)
                {
                    return NotFound();
                }

                // 1. Удаляем все результаты тестов, связанные с тестами курса
                var testIds = course.Tests.Select(t => t.Id).ToList();
                if (testIds.Any())
                {
                    var testResults = await _context.TestResults
                        .Where(tr => testIds.Contains(tr.TestId ?? 0))
                        .ToListAsync();
                    _context.TestResults.RemoveRange(testResults);
                }

                // 2. Удаляем все ответы на вопросы
                foreach (var test in course.Tests)
                {
                    foreach (var question in test.Questions)
                    {
                        _context.Answers.RemoveRange(question.Answers);
                    }
                }

                // 3. Удаляем все вопросы
                foreach (var test in course.Tests)
                {
                    _context.Questions.RemoveRange(test.Questions);
                }

                // 4. Удаляем все тесты
                _context.Tests.RemoveRange(course.Tests);

                // 5. Удаляем все уроки
                _context.Lessons.RemoveRange(course.Lessons);

                // 6. Удаляем прогресс уроков для этого курса
                var lessonIds = course.Lessons.Select(l => l.Id).ToList();
                if (lessonIds.Any())
                {
                    var lessonProgress = await _context.LessonProgress
                        .Where(lp => lessonIds.Contains(lp.LessonId))
                        .ToListAsync();
                    _context.LessonProgress.RemoveRange(lessonProgress);
                }

                // 7. Удаляем тренажеры, связанные с курсом
                var simulators = await _context.Simulators
                    .Where(s => s.CourseId == id)
                    .ToListAsync();
                if (simulators.Any())
                {
                    foreach (var simulator in simulators)
                    {
                        var simulatorResults = await _context.SimulatorResults
                            .Where(sr => sr.SimulatorId == simulator.Id)
                            .ToListAsync();
                        _context.SimulatorResults.RemoveRange(simulatorResults);
                    }
                    _context.Simulators.RemoveRange(simulators);
                }

                // 8. Удаляем оценки и отзывы курса
                var ratings = await _context.CourseRatings
                    .Where(r => r.CourseId == id)
                    .ToListAsync();
                _context.CourseRatings.RemoveRange(ratings);

                var reviews = await _context.CourseReviews
                    .Where(r => r.CourseId == id)
                    .ToListAsync();
                _context.CourseReviews.RemoveRange(reviews);

                // 9. Удаляем сам курс
                _context.Courses.Remove(course);

                // Сохраняем изменения
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Курс успешно удален";
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при удалении курса: {ex.Message}");
                Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                TempData["ErrorMessage"] = $"Ошибка при удалении курса: {ex.InnerException?.Message ?? ex.Message}";
            }

            return RedirectToPage();
        }
    }
}
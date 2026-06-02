using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using System.Security.Claims; 
using OnlineLearningSystem.Utilities;

namespace OnlineLearningSystem.Pages.Public.Lessons
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public LessonDetailViewModel Lesson { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            try
            {
                if (User.IsInRole("manager"))
                {
                    return RedirectToPage("/AccessDenied");
                }
    
                if (!RoleHelper.CanLearn(User))
                {
                    return RedirectToPage("/AccessDenied");
                }
                var lesson = await _context.Lessons
                    .Include(l => l.Course)
                    .FirstOrDefaultAsync(l => l.Id == id);

                if (lesson == null)
                {
                    return NotFound();
                }

                // Отмечаем просмотр урока
                await MarkLessonAsCompleted(id);

                // Получаем все уроки этого курса для навигации
                var courseLessons = await _context.Lessons
                    .Where(l => l.CourseId == lesson.CourseId)
                    .OrderBy(l => l.Id)
                    .Select(l => new { l.Id, l.Title })
                    .ToListAsync();

                // Находим текущий, следующий и предыдущий уроки
                var currentIndex = courseLessons.FindIndex(l => l.Id == id);
            
                Lesson.Id = lesson.Id;
                Lesson.Title = lesson.Title;
                Lesson.Content = lesson.Content;
                Lesson.VideoUrl = lesson.VideoUrl;
                Lesson.CourseId = lesson.CourseId ?? 0;
                Lesson.CourseTitle = lesson.Course?.Title ?? "Без названия";
                
                Lesson.HasPreviousLesson = currentIndex > 0;
                Lesson.HasNextLesson = currentIndex < courseLessons.Count - 1;

                if (Lesson.HasPreviousLesson)
                {
                    Lesson.PreviousLessonId = courseLessons[currentIndex - 1].Id;
                }
            
                if (Lesson.HasNextLesson)
                {
                    Lesson.NextLessonId = courseLessons[currentIndex + 1].Id;
                }

                return Page();
            }
            catch (Exception ex)
            {
                return StatusCode(500, $"Internal server error: {ex.Message}");
            }
        }

        private async Task MarkLessonAsCompleted(int lessonId)
        {
            try
            {
                Console.WriteLine($"=== MarkLessonAsCompleted вызван для урока {lessonId} ===");
        
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                Console.WriteLine($"Email пользователя: {userEmail}");
        
                if (string.IsNullOrEmpty(userEmail))
                    return;

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
                Console.WriteLine($"Пользователь найден: {user != null}, ID: {user?.Id}");
        
                if (user == null)
                    return;

                // Проверяем, не отмечали ли уже этот урок
                var existing = await _context.LessonProgress
                    .FirstOrDefaultAsync(lp => lp.UserId == user.Id && lp.LessonId == lessonId);
                Console.WriteLine($"Урок уже отмечен: {existing != null}");

                if (existing == null)
                {
                    var progress = new LessonProgress
                    {
                        UserId = user.Id,
                        LessonId = lessonId,
                        CompletedAt = DateTime.Now
                    };
                    _context.LessonProgress.Add(progress);
                    await _context.SaveChangesAsync();
                    Console.WriteLine($"Прогресс сохранен для урока {lessonId}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка в MarkLessonAsCompleted: {ex.Message}");
                Console.WriteLine($"Стек: {ex.StackTrace}");
            }
        }

        public async Task<IActionResult> OnPostMarkCompleteAsync(int id)
        {
            try
            {
                Console.WriteLine($"=== Начало отметки урока {id} ===");
        
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                Console.WriteLine($"Email пользователя: {userEmail}");
        
                if (string.IsNullOrEmpty(userEmail))
                {
                    Console.WriteLine("Email пользователя пуст");
                    TempData["ErrorMessage"] = "Не удалось определить пользователя";
                    return RedirectToPage(new { id });
                }

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
                Console.WriteLine($"Пользователь найден: {user != null}, ID: {user?.Id}");
        
                if (user == null)
                {
                    Console.WriteLine("Пользователь не найден в БД");
                    TempData["ErrorMessage"] = "Пользователь не найден";
                    return RedirectToPage(new { id });
                }

                // Проверяем, не отмечен ли уже урок
                var existing = await _context.LessonProgress
                    .FirstOrDefaultAsync(lp => lp.UserId == user.Id && lp.LessonId == id);
                Console.WriteLine($"Урок уже отмечен: {existing != null}");

                if (existing == null)
                {
                    var progress = new LessonProgress
                    {
                        UserId = user.Id,
                        LessonId = id,
                        CompletedAt = DateTime.Now
                    };
                    _context.LessonProgress.Add(progress);
                    Console.WriteLine("Запись добавлена в контекст");
            
                    await _context.SaveChangesAsync();
                    Console.WriteLine("Изменения сохранены");
            
                    TempData["SuccessMessage"] = "Урок отмечен как пройденный!";
                }
                else
                {
                    TempData["InfoMessage"] = "Вы уже прошли этот урок";
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при отметке урока: {ex.Message}");
                Console.WriteLine($"Стек: {ex.StackTrace}");
                TempData["ErrorMessage"] = $"Ошибка при отметке урока: {ex.Message}";
            }

            return RedirectToPage(new { id });
        }
    }
}
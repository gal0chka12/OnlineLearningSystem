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
    public class CertificateModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public CertificateModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public CertificateViewModel Certificate { get; set; } = new();
        public bool CanGenerateCertificate { get; set; }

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
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null)
            {
                return NotFound();
             }

            // Получаем ID уроков курса
            var lessonIds = course.Lessons?.Select(l => l.Id).ToList() ?? new List<int>();

            // Проверяем, все ли уроки пройдены
            var completedLessons = await _context.LessonProgress
                .CountAsync(lp => lp.UserId == user.Id && lessonIds.Contains(lp.LessonId));
    
            var allLessonsCompleted = completedLessons >= (course.Lessons?.Count ?? 0);

            // Получаем ID тестов курса
            var testIds = course.Tests?.Select(t => t.Id).ToList() ?? new List<int>();

            // Проверяем, все ли тесты пройдены успешно (средний балл по каждому тесту >= 70)
            var allTestsPassed = true;
            double averageScore = 0;
            var testResults = new List<TestResult>();

            if (testIds.Any())
            {
                foreach (var testId in testIds)
                {
                    var testAttempts = await _context.TestResults
                        .Where(tr => tr.UserId == user.Id && tr.TestId == testId)
                        .ToListAsync();

                    if (testAttempts.Any())
                    {
                        var bestScore = testAttempts.Max(tr => tr.Score ?? 0);
                        if (bestScore < 70)
                        {
                            allTestsPassed = false;
                            break;
                        }
                        averageScore += bestScore;
                    }
                    else
                    {
                        allTestsPassed = false;
                        break;
                    }
                }
                averageScore = testIds.Any() ? averageScore / testIds.Count : 0;
            }

            CanGenerateCertificate = allLessonsCompleted && allTestsPassed;

            if (CanGenerateCertificate)
            {
                Certificate.CourseId = course.Id;
                Certificate.CourseTitle = course.Title;
                Certificate.UserName = user.FullName ?? user.Email ?? "Пользователь";
                Certificate.CompletionDate = DateTime.Now;
                Certificate.TotalLessons = course.Lessons?.Count ?? 0;
                Certificate.CompletedLessons = completedLessons;
                Certificate.AverageScore = averageScore;
                Certificate.CertificateNumber = $"CERT-{course.Id}-{user.Id}-{DateTime.Now:yyyyMMddHHmm}";
            }
            else
            {
                // Добавляем отладку
                Console.WriteLine($"allLessonsCompleted: {allLessonsCompleted} ({completedLessons}/{course.Lessons?.Count})");
                Console.WriteLine($"allTestsPassed: {allTestsPassed}");
            }

            return Page();
        }
    }
}
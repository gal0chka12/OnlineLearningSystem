using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using OnlineLearningSystem.Utilities;
using OnlineLearningSystem.Services;
using System.Security.Claims;
using System.Text.Json;

namespace OnlineLearningSystem.Pages.Public.Tests
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly NotificationService _notificationService;

        public IndexModel(OnlineLearningSystemContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public TestDetailViewModel Test { get; set; } = new();
        public TestResultViewModel? Result { get; set; }

        [BindProperty]
        public Dictionary<int, List<string>> Answers { get; set; } = new(); // Для множественного выбора
        [BindProperty]
        public Dictionary<int, string> SingleAnswers { get; set; } = new(); // Для одиночного выбора

        // ========== ЭТОТ МЕТОД OnGetAsync ==========
        public async Task<IActionResult> OnGetAsync(int id)
        {
            if (User.IsInRole("manager"))
            {
                return RedirectToPage("/AccessDenied");
            }

            if (!RoleHelper.CanLearn(User))
            {
                return RedirectToPage("/AccessDenied");
            }

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            
            if (user != null)
            {
                var passedTest = await _context.TestResults
                    .AnyAsync(tr => tr.UserId == user.Id && tr.TestId == id && tr.Passed == true);
                
                if (passedTest)
                {
                    TempData["ErrorMessage"] = "Вы уже успешно прошли этот тест.";
                    var testInfo = await _context.Tests.FindAsync(id);
                    return RedirectToPage("/Public/Courses/Index", new { id = testInfo?.CourseId });
                }
            }

            var test = await _context.Tests
                .Include(t => t.Course)
                .Include(t => t.Questions)
                    .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (test == null)
            {
                return NotFound();
            }

            Test.Id = test.Id;
            Test.Title = test.Title;
            Test.CourseId = test.CourseId ?? 0;
            Test.CourseTitle = test.Course?.Title ?? "Без названия";

            foreach (var question in test.Questions)
            {
                Test.Questions.Add(new TestQuestionViewModel
                {
                    Id = question.Id,
                    QuestionText = question.QuestionText,
                    Answers = question.Answers.Select(a => new TestAnswerViewModel
                    {
                        Id = a.Id,
                        AnswerText = a.AnswerText,
                        IsCorrect = a.IsCorrect ?? false
                    }).ToList()
                });
            }

            return Page();
        }

        // ========== МЕТОД OnPostAsync ==========
        public async Task<IActionResult> OnPostAsync(int id)
        {
            int? courseId = null;
            
            try
            {
                var test = await _context.Tests
                    .Include(t => t.Course)
                    .Include(t => t.Questions)
                        .ThenInclude(q => q.Answers)
                    .FirstOrDefaultAsync(t => t.Id == id);

                if (test == null)
                {
                    return NotFound();
                }

                courseId = test.CourseId;

                // Получаем пользователя
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
                
                if (user == null)
                {
                    return NotFound();
                }

                // Проверяем, проходил ли пользователь тест успешно
                var passedTest = await _context.TestResults
                    .AnyAsync(tr => tr.UserId == user.Id && tr.TestId == id && tr.Passed == true);

                if (passedTest)
                {
                    TempData["InfoMessage"] = "Вы уже успешно прошли этот тест.";
                    return RedirectToPage("/Public/Courses/Index", new { id = courseId });
                }

                // Подсчет результатов
                int correctAnswers = 0;
                int totalQuestions = test.Questions.Count;
                var questionResults = new List<QuestionResultViewModel>();

                foreach (var question in test.Questions)
                {
                    var correctAnswerIds = question.Answers
                        .Where(a => a.IsCorrect == true)
                        .Select(a => a.Id.ToString())
                        .ToList();

                    var userAnswerIds = new List<string>();

                    // Проверяем, есть ли ответ для этого вопроса
                    if (SingleAnswers.ContainsKey(question.Id))
                    {
                        userAnswerIds.Add(SingleAnswers[question.Id]);
                    }
                    else if (Answers.ContainsKey(question.Id))
                    {
                        userAnswerIds = Answers[question.Id];
                    }

                    var isCorrect = correctAnswerIds.Count == userAnswerIds.Count && 
                                   !correctAnswerIds.Except(userAnswerIds).Any();

                    if (isCorrect)
                    {
                        correctAnswers++;
                    }

                    // Формируем текст правильного ответа для отображения
                    var correctAnswerText = string.Join(", ", question.Answers
                        .Where(a => a.IsCorrect == true)
                        .Select(a => a.AnswerText));

                    var userAnswerText = string.Join(", ", question.Answers
                        .Where(a => userAnswerIds.Contains(a.Id.ToString()))
                        .Select(a => a.AnswerText));

                    questionResults.Add(new QuestionResultViewModel
                    {
                        QuestionText = question.QuestionText,
                        IsCorrect = isCorrect,
                        UserAnswer = string.IsNullOrEmpty(userAnswerText) ? "Нет ответа" : userAnswerText,
                        CorrectAnswer = correctAnswerText
                    });
                }

                // Вычисляем баллы (в процентах)
                int score = totalQuestions > 0 ? (int)Math.Round((double)correctAnswers / totalQuestions * 100) : 0;
                bool passed = score >= 70;

                // Сохраняем результат
                var testResult = new TestResult
                {
                    UserId = user.Id,
                    TestId = id,
                    Score = score,
                    Passed = passed,
                    CompletedAt = DateTime.Now,
                    AttemptNumber = await _context.TestResults
                        .CountAsync(tr => tr.TestId == id && tr.UserId == user.Id) + 1
                };

                _context.TestResults.Add(testResult);
                // После сохранения результата
                await _context.SaveChangesAsync();

                // Проверяем, завершен ли курс
                await CheckCourseCompletion(user.Id, test.CourseId ?? 0);

                // Уведомление
                await _notificationService.NotifyTestCompletedAsync(user.Id, id, test.Title ?? "Тест", score, passed);

                // Формируем результат для отображения
                Result = new TestResultViewModel
                {
                    TestId = id,
                    TestTitle = test.Title,
                    Score = score,
                    MaxScore = 100,
                    Passed = passed,
                    CorrectAnswers = correctAnswers,
                    TotalQuestions = totalQuestions,
                    QuestionResults = questionResults
                };

                // Загружаем тест для отображения вопросов (с результатами)
                Test.Id = test.Id;
                Test.Title = test.Title;
                Test.CourseId = test.CourseId ?? 0;
                Test.CourseTitle = test.Course?.Title ?? "Без названия";

                foreach (var question in test.Questions)
                {
                    Test.Questions.Add(new TestQuestionViewModel
                    {
                        Id = question.Id,
                        QuestionText = question.QuestionText,
                        Answers = question.Answers.Select(a => new TestAnswerViewModel
                        {
                            Id = a.Id,
                            AnswerText = a.AnswerText,
                        }).ToList()
                    });
                }

                return Page();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при завершении теста: {ex.Message}");
                Console.WriteLine($"Стек: {ex.StackTrace}");
    
                TempData["ErrorMessage"] = $"Произошла ошибка: {ex.Message}";
                return RedirectToPage("/Public/Courses/All");
            }
        }

        private async Task CheckCourseCompletion(int userId, int courseId)
        {
            var course = await _context.Courses
                .Include(c => c.Lessons)
                .Include(c => c.Tests)
                .FirstOrDefaultAsync(c => c.Id == courseId);

            if (course == null) return;

            // Получаем ID уроков курса
            var lessonIds = course.Lessons?.Select(l => l.Id).ToList() ?? new List<int>();

            // Проверяем все ли уроки пройдены
            var completedLessons = await _context.LessonProgress
                .CountAsync(lp => lp.UserId == userId && lessonIds.Contains(lp.LessonId));
    
            var allLessonsCompleted = completedLessons >= (course.Lessons?.Count ?? 0);

            // Проверяем все ли тесты пройдены успешно
            var testIds = course.Tests?.Select(t => t.Id).ToList() ?? new List<int>();
    
            var passedTests = 0;
            if (testIds.Any())
            {
                passedTests = await _context.TestResults
                    .CountAsync(tr => tr.UserId == userId && testIds.Contains(tr.TestId ?? 0) && tr.Passed == true);
            }
    
            var allTestsPassed = passedTests >= (course.Tests?.Count ?? 0);

            if (allLessonsCompleted && allTestsPassed)
            {
                // Создаем уведомление о завершении курса
                await _notificationService.CreateNotificationAsync(
                    userId,
                    "Курс завершен!",
                    $"Поздравляем! Вы успешно завершили курс \"{course.Title}\". Сертификат доступен в личном кабинете.",
                    "Success",
                    $"/Profile/Certificate?courseId={courseId}"
                );
        
                // Устанавливаем TempData для отображения сообщения
                TempData["CourseCompleted"] = $"Поздравляем! Вы завершили курс \"{course.Title}\"! Сертификат доступен в личном кабинете.";
            }
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.Services;
using System.Security.Claims;

namespace OnlineLearningSystem.Pages.Public.Simulators
{
    [Authorize]
    public class RunModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly NotificationService _notificationService;

        public RunModel(OnlineLearningSystemContext context, NotificationService notificationService)
        {
            _context = context;
            _notificationService = notificationService;
        }

        public Simulator? Simulator { get; set; }
        public List<SimulatorStep> Steps { get; set; } = new();
        public int CurrentStep { get; set; } = 1;
        public int TotalSteps { get; set; }
        public bool IsCompleted { get; set; }
        public int Score { get; set; }
        public List<UserAnswer> UserAnswers { get; set; } = new();
        public bool IsPassed { get; set; }

        [BindProperty]
        public string? SelectedAnswer { get; set; }

        public class UserAnswer
        {
            public int StepNumber { get; set; }
            public string? Answer { get; set; }
            public bool IsCorrect { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            Simulator = await _context.Simulators
                .Include(s => s.SimulatorSteps)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (Simulator == null)
            {
                return NotFound();
            }

            Steps = Simulator.SimulatorSteps.OrderBy(s => s.StepNumber).ToList();
            TotalSteps = Steps.Count;

            if (!Steps.Any())
            {
                TempData["ErrorMessage"] = "Этот тренажер еще не настроен";
                return RedirectToPage("Index");
            }

            // Очищаем предыдущие ответы
            HttpContext.Session.Remove($"Simulator_{id}_Answers");
            HttpContext.Session.Remove($"Simulator_{id}_CurrentStep");

            CurrentStep = 1;
            IsCompleted = false;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int id)
        {
            Simulator = await _context.Simulators
                .Include(s => s.SimulatorSteps)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (Simulator == null)
            {
                return NotFound();
            }

            Steps = Simulator.SimulatorSteps.OrderBy(s => s.StepNumber).ToList();
            TotalSteps = Steps.Count;

            // Получаем текущий шаг из сессии
            CurrentStep = HttpContext.Session.GetInt32($"Simulator_{id}_CurrentStep") ?? 1;
            
            // Получаем сохраненные ответы
            var answersJson = HttpContext.Session.GetString($"Simulator_{id}_Answers");
            var userAnswers = string.IsNullOrEmpty(answersJson) 
                ? new List<UserAnswer>() 
                : System.Text.Json.JsonSerializer.Deserialize<List<UserAnswer>>(answersJson) ?? new List<UserAnswer>();

            // Проверяем текущий ответ
            var currentStepData = Steps[CurrentStep - 1];
            var isCorrect = SelectedAnswer == currentStepData.CorrectAnswer;

            userAnswers.Add(new UserAnswer
            {
                StepNumber = CurrentStep,
                Answer = SelectedAnswer,
                IsCorrect = isCorrect
            });

            // Сохраняем ответы
            HttpContext.Session.SetString($"Simulator_{id}_Answers", 
                System.Text.Json.JsonSerializer.Serialize(userAnswers));

            // Если это последний шаг - показываем результаты
            if (CurrentStep == TotalSteps)
            {
                // Подсчитываем результат
                var correctCount = userAnswers.Count(a => a.IsCorrect);
                Score = (int)Math.Round((double)correctCount / TotalSteps * 100);
                var passed = Score >= 70;
                IsPassed = passed;

                // Сохраняем результат в БД
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

                if (user != null)
                {
                    var result = new SimulatorResult
                    {
                        UserId = user.Id,
                        SimulatorId = id,
                        Score = Score,
                        CompletedAt = DateTime.Now
                    };
                    _context.SimulatorResults.Add(result);
                    await _context.SaveChangesAsync();

                    // Уведомление
                    await _notificationService.CreateNotificationAsync(
                        user.Id,
                        passed ? "Тренажер пройден!" : "Тренажер не пройден",
                        passed 
                            ? $"Вы успешно прошли тренажер \"{Simulator.Title}\" с результатом {Score}%"
                            : $"Тренажер \"{Simulator.Title}\" не пройден. Правильных ответов: {correctCount} из {TotalSteps}",
                        passed ? "Success" : "Danger",
                        $"/Simulators/{id}"
                    );
                }

                IsCompleted = true;
                UserAnswers = userAnswers;

                // Очищаем сессию
                HttpContext.Session.Remove($"Simulator_{id}_Answers");
                HttpContext.Session.Remove($"Simulator_{id}_CurrentStep");

                return Page();
            }

            // Переходим к следующему шагу
            CurrentStep++;
            HttpContext.Session.SetInt32($"Simulator_{id}_CurrentStep", CurrentStep);
            UserAnswers = userAnswers;

            return Page();
        }
    }
}
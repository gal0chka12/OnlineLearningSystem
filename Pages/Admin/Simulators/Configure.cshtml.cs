using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using System.Text.Json;

namespace OnlineLearningSystem.Pages.Admin.Simulators
{
    [Authorize(Roles = "admin,manager,teacher")]
    public class ConfigureModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public ConfigureModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        [BindProperty]
        public SimulatorConfigViewModel Config { get; set; } = new();

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var simulator = await _context.Simulators
                .Include(s => s.SimulatorSteps)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (simulator == null)
            {
                return NotFound();
            }

            Config.SimulatorId = simulator.Id;
            Config.SimulatorTitle = simulator.Title;

            // Загружаем существующие шаги
            foreach (var step in simulator.SimulatorSteps.OrderBy(s => s.StepNumber))
            {
                Config.Steps.Add(new SimulatorStepConfigViewModel
                {
                    Id = step.Id,
                    Instruction = step.Instruction,
                    Question = step.Question,
                    OptionsText = step.Options,
                    CorrectAnswer = step.CorrectAnswer,
                    Explanation = step.Explanation
                });
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var simulator = await _context.Simulators
                .Include(s => s.SimulatorSteps)
                .FirstOrDefaultAsync(s => s.Id == Config.SimulatorId);

            if (simulator == null)
            {
                return NotFound();
            }

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Удаляем старые шаги
            _context.SimulatorSteps.RemoveRange(simulator.SimulatorSteps);

            // Добавляем новые шаги
            int stepNumber = 1;
            foreach (var step in Config.Steps)
            {
                // Проверяем, что правильный ответ есть в списке вариантов
                var options = step.Options;
                if (!options.Contains(step.CorrectAnswer))
                {
                    ModelState.AddModelError(string.Empty, 
                        $"Правильный ответ для шага {stepNumber} должен быть одним из вариантов: {string.Join(", ", options)}");
                    return Page();
                }

                var newStep = new SimulatorStep
                {
                    SimulatorId = simulator.Id,
                    StepNumber = stepNumber++,
                    Instruction = step.Instruction,
                    Question = step.Question,
                    Options = step.OptionsText,
                    CorrectAnswer = step.CorrectAnswer,
                    Explanation = step.Explanation
                };
                _context.SimulatorSteps.Add(newStep);
            }

            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Сценарий тренажера сохранен";
            return RedirectToPage("Index");
        }
    }
}
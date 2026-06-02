using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace OnlineLearningSystem.ViewModels
{
    public class SimulatorConfigViewModel
    {
        public int SimulatorId { get; set; }
        public string? SimulatorTitle { get; set; }
        public List<SimulatorStepConfigViewModel> Steps { get; set; } = new();
    }

    public class SimulatorStepConfigViewModel
    {
        public int Id { get; set; }
        
        [Display(Name = "Инструкция")]
        public string? Instruction { get; set; }
        
        [Required(ErrorMessage = "Вопрос обязателен")]
        [Display(Name = "Вопрос")]
        public string Question { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Варианты ответов обязательны")]
        [Display(Name = "Варианты ответов (каждый с новой строки)")]
        public string OptionsText { get; set; } = string.Empty;
        
        [Required(ErrorMessage = "Выберите правильный ответ")]
        [Display(Name = "Правильный ответ")]
        public string CorrectAnswer { get; set; } = string.Empty;
        
        [Display(Name = "Объяснение")]
        public string? Explanation { get; set; }
        
        public List<string> Options => string.IsNullOrEmpty(OptionsText) 
            ? new List<string>() 
            : OptionsText.Split('\n', StringSplitOptions.RemoveEmptyEntries)
                         .Select(o => o.Trim())
                         .Where(o => !string.IsNullOrEmpty(o))
                         .ToList();
    }
}
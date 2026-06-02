using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineLearningSystem.Pages.Admin.Courses.Tests.Questions.Answers
{
    [Authorize(Roles = "admin,manager,teacher")]
    public class CreateModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public CreateModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        [BindProperty]
        public CreateAnswerInput Input { get; set; } = new();

        public string QuestionText { get; set; } = string.Empty;
        public int QuestionId { get; set; }
        public int TestId { get; set; }

        public class CreateAnswerInput
        {
            [Required(ErrorMessage = "Текст ответа обязателен")]
            [Display(Name = "Текст ответа")]
            public string AnswerText { get; set; } = string.Empty;

            [Display(Name = "Правильный ответ")]
            public bool IsCorrect { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int questionId, int testId)
        {
            var question = await _context.Questions.FindAsync(questionId);
            if (question == null)
            {
                return NotFound();
            }

            QuestionId = questionId;
            QuestionText = question.QuestionText ?? "Без текста";
            TestId = testId;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int questionId, int testId)
        {
            var question = await _context.Questions.FindAsync(questionId);
            if (question == null)
            {
                return NotFound();
            }

            QuestionId = questionId;
            QuestionText = question.QuestionText ?? "Без текста";
            TestId = testId;

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var answer = new Answer
            {
                AnswerText = Input.AnswerText,
                IsCorrect = Input.IsCorrect,
                QuestionId = questionId
            };

            _context.Answers.Add(answer);
            await _context.SaveChangesAsync();

            return RedirectToPage("/Admin/Courses/Tests/Questions/Index", new { testId });
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineLearningSystem.Pages.Admin.Courses.Tests.Questions.Answers
{
    [Authorize(Roles = "admin,manager,teacher")]
    public class EditModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public EditModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        [BindProperty]
        public EditAnswerInput Input { get; set; } = new();

        public string QuestionText { get; set; } = string.Empty;
        public int QuestionId { get; set; }
        public int TestId { get; set; }

        public class EditAnswerInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Текст ответа обязателен")]
            [Display(Name = "Текст ответа")]
            public string AnswerText { get; set; } = string.Empty;

            [Display(Name = "Правильный ответ")]
            public bool IsCorrect { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id, int questionId, int testId)
        {
            var answer = await _context.Answers
                .Include(a => a.Question)
                .FirstOrDefaultAsync(a => a.Id == id && a.QuestionId == questionId);

            if (answer == null)
            {
                return NotFound();
            }

            QuestionId = questionId;
            QuestionText = answer.Question?.QuestionText ?? "Без текста";
            TestId = testId;

            Input.Id = answer.Id;
            Input.AnswerText = answer.AnswerText ?? "";
            Input.IsCorrect = answer.IsCorrect ?? false;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int questionId, int testId)
        {
            var answer = await _context.Answers.FindAsync(Input.Id);
            if (answer == null)
            {
                return NotFound();
            }

            QuestionId = questionId;
            TestId = testId;

            if (!ModelState.IsValid)
            {
                var question = await _context.Questions.FindAsync(questionId);
                QuestionText = question?.QuestionText ?? "Без текста";
                return Page();
            }

            answer.AnswerText = Input.AnswerText;
            answer.IsCorrect = Input.IsCorrect;

            await _context.SaveChangesAsync();

            return RedirectToPage("/Admin/Courses/Tests/Questions/Index", new { testId });
        }
    }
}
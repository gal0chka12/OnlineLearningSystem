using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineLearningSystem.Pages.Admin.Courses.Tests.Questions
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
        public CreateQuestionInput Input { get; set; } = new();

        public string TestTitle { get; set; } = string.Empty;
        public int TestId { get; set; }

        public class CreateQuestionInput
        {
            [Required(ErrorMessage = "Текст вопроса обязателен")]
            [Display(Name = "Текст вопроса")]
            public string QuestionText { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGetAsync(int testId)
        {
            var test = await _context.Tests.FindAsync(testId);
            if (test == null)
            {
                return NotFound();
            }

            TestId = testId;
            TestTitle = test.Title ?? "Без названия";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int testId)
        {
            var test = await _context.Tests.FindAsync(testId);
            if (test == null)
            {
                return NotFound();
            }

            TestId = testId;
            TestTitle = test.Title ?? "Без названия";

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var question = new Question
            {
                QuestionText = Input.QuestionText,
                TestId = testId
            };

            _context.Questions.Add(question);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index", new { testId });
        }
    }
}
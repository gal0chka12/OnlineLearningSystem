using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineLearningSystem.Pages.Admin.Courses.Tests.Questions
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
        public EditQuestionInput Input { get; set; } = new();

        public string TestTitle { get; set; } = string.Empty;
        public int TestId { get; set; }

        public class EditQuestionInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Текст вопроса обязателен")]
            [Display(Name = "Текст вопроса")]
            public string QuestionText { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var question = await _context.Questions
                .Include(q => q.Test)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question == null)
            {
                return NotFound();
            }

            TestId = question.TestId ?? 0;
            TestTitle = question.Test?.Title ?? "Без названия";

            Input.Id = question.Id;
            Input.QuestionText = question.QuestionText ?? "";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var question = await _context.Questions.FindAsync(Input.Id);
            if (question == null)
            {
                return NotFound();
            }

            TestId = question.TestId ?? 0;

            if (!ModelState.IsValid)
            {
                var test = await _context.Tests.FindAsync(TestId);
                TestTitle = test?.Title ?? "Без названия";
                return Page();
            }

            question.QuestionText = Input.QuestionText;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index", new { testId = TestId });
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;

namespace OnlineLearningSystem.Pages.Admin.Courses.Tests.Questions
{
    [Authorize(Roles = "admin,manager,teacher")]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public List<QuestionViewModel> Questions { get; set; } = new();
        public string TestTitle { get; set; } = string.Empty;
        public int TestId { get; set; }
        public int CourseId { get; set; }

        public async Task<IActionResult> OnGetAsync(int testId)
        {
            var test = await _context.Tests
                .Include(t => t.Course)
                .FirstOrDefaultAsync(t => t.Id == testId);

            if (test == null)
            {
                return NotFound();
            }

            TestId = testId;
            TestTitle = test.Title ?? "Без названия";
            CourseId = test.CourseId ?? 0;

            Questions = await _context.Questions
                .Where(q => q.TestId == testId)
                .Include(q => q.Answers)
                .Select(q => new QuestionViewModel
                {
                    Id = q.Id,
                    QuestionText = q.QuestionText,
                    TestId = testId,
                    Answers = q.Answers.Select(a => new AnswerViewModel
                    {
                        Id = a.Id,
                        AnswerText = a.AnswerText,
                        IsCorrect = a.IsCorrect ?? false,
                        QuestionId = a.QuestionId ?? 0
                    }).ToList()
                })
                .ToListAsync();

            return Page();
        }

        // Удаление вопроса
        public async Task<IActionResult> OnPostDeleteAsync(int id, int testId)
        {
            var question = await _context.Questions
                .Include(q => q.Answers)
                .FirstOrDefaultAsync(q => q.Id == id);

            if (question != null)
            {
                _context.Answers.RemoveRange(question.Answers);
                _context.Questions.Remove(question);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { testId });
        }

        // Удаление ответа
        public async Task<IActionResult> OnPostDeleteAnswerAsync(int id, int questionId, int testId)
        {
            var answer = await _context.Answers.FindAsync(id);
            if (answer != null)
            {
                _context.Answers.Remove(answer);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { testId });
        }
    }
}
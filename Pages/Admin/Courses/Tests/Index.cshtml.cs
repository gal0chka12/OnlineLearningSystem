using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;

namespace OnlineLearningSystem.Pages.Admin.Courses.Tests
{
    [Authorize(Roles = "admin,manager,teacher")]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public List<TestViewModel> Tests { get; set; } = new();
        public string CourseTitle { get; set; } = string.Empty;
        public int CourseId { get; set; }

        public async Task<IActionResult> OnGetAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                return NotFound();
            }

            CourseId = courseId;
            CourseTitle = course.Title ?? "Без названия";

            Tests = await _context.Tests
                .Where(t => t.CourseId == courseId)
                .Include(t => t.Questions)
                .Select(t => new TestViewModel
                {
                    Id = t.Id,
                    Title = t.Title,
                    CourseId = courseId,
                    QuestionsCount = t.Questions.Count
                })
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id, int courseId)
        {
            var test = await _context.Tests
                .Include(t => t.Questions)
                .ThenInclude(q => q.Answers)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (test != null)
            {
                // Удаляем все связанные ответы и вопросы
                foreach (var question in test.Questions)
                {
                    _context.Answers.RemoveRange(question.Answers);
                }
                _context.Questions.RemoveRange(test.Questions);
                _context.Tests.Remove(test);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { courseId });
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;

namespace OnlineLearningSystem.Pages.Admin.Courses.Tests.Questions.Answers
{
    [Authorize(Roles = "admin,manager,teacher")]
    public class DeleteModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public DeleteModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnPostAsync(int id, int questionId, int testId)
        {
            var answer = await _context.Answers.FindAsync(id);
            if (answer != null)
            {
                _context.Answers.Remove(answer);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage("/Admin/Courses/Tests/Questions/Index", new { testId });
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineLearningSystem.Pages.Admin.Courses.Tests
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
        public EditTestInput Input { get; set; } = new();

        public string CourseTitle { get; set; } = string.Empty;
        public int CourseId { get; set; }

        public class EditTestInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Название теста обязательно")]
            [Display(Name = "Название теста")]
            public string Title { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var test = await _context.Tests
                .Include(t => t.Course)
                .FirstOrDefaultAsync(t => t.Id == id);

            if (test == null)
            {
                return NotFound();
            }

            CourseId = test.CourseId ?? 0;
            CourseTitle = test.Course?.Title ?? "Без названия";

            Input.Id = test.Id;
            Input.Title = test.Title ?? "";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var test = await _context.Tests.FindAsync(Input.Id);
            if (test == null)
            {
                return NotFound();
            }

            CourseId = test.CourseId ?? 0;

            if (!ModelState.IsValid)
            {
                var course = await _context.Courses.FindAsync(CourseId);
                CourseTitle = course?.Title ?? "Без названия";
                return Page();
            }

            test.Title = Input.Title;

            await _context.SaveChangesAsync();

            return RedirectToPage("Index", new { courseId = CourseId });
        }
    }
}
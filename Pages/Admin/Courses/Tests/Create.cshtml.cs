using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineLearningSystem.Pages.Admin.Courses.Tests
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
        public CreateTestInput Input { get; set; } = new();

        public string CourseTitle { get; set; } = string.Empty;
        public int CourseId { get; set; }

        public class CreateTestInput
        {
            [Required(ErrorMessage = "Название теста обязательно")]
            [Display(Name = "Название теста")]
            public string Title { get; set; } = string.Empty;
        }

        public async Task<IActionResult> OnGetAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                return NotFound();
            }

            CourseId = courseId;
            CourseTitle = course.Title ?? "Без названия";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                return NotFound();
            }

            CourseId = courseId;
            CourseTitle = course.Title ?? "Без названия";

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var test = new Test
            {
                Title = Input.Title,
                CourseId = courseId
            };

            _context.Tests.Add(test);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index", new { courseId });
        }
    }
}
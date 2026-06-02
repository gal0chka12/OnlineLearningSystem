using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;

namespace OnlineLearningSystem.Pages.Admin.Courses.Lessons
{
    [Authorize(Roles = "admin,manager,teacher")]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public List<LessonViewModel> Lessons { get; set; } = new();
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

            Lessons = await _context.Lessons
                .Where(l => l.CourseId == courseId)
                .Select(l => new LessonViewModel
                {
                    Id = l.Id,
                    Title = l.Title,
                    Content = l.Content,
                    VideoUrl = l.VideoUrl,
                    CourseId = courseId
                })
                .ToListAsync();

            return Page();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id, int courseId)
        {
            var lesson = await _context.Lessons.FindAsync(id);
            if (lesson != null)
            {
                _context.Lessons.Remove(lesson);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { courseId });
        }
    }
}
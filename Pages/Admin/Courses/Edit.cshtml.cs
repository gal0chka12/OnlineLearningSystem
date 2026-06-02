using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineLearningSystem.Pages.Admin.Courses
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
        public EditCourseInput Input { get; set; } = new();

        public List<SelectListItem> Users { get; set; } = new();

        public class EditCourseInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Название курса обязательно")]
            [Display(Name = "Название курса")]
            public string Title { get; set; } = string.Empty;

            [Display(Name = "Описание")]
            public string? Description { get; set; }

            [Display(Name = "Автор")]
            public int? CreatedBy { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null)
            {
                return NotFound();
            }

            Input.Id = course.Id;
            Input.Title = course.Title ?? "";
            Input.Description = course.Description;
            Input.CreatedBy = course.CreatedBy;

            await LoadUsersAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadUsersAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var course = await _context.Courses.FindAsync(Input.Id);
            if (course == null)
            {
                return NotFound();
            }

            course.Title = Input.Title;
            course.Description = Input.Description;
            course.CreatedBy = Input.CreatedBy;

            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }

        private async Task LoadUsersAsync()
        {
            Users = await _context.Users
                .Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.FullName ?? u.Email ?? "Без имени"
                })
                .ToListAsync();
        }
    }
}
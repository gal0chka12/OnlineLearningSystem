using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;
using System.Security.Claims;

namespace OnlineLearningSystem.Pages.Admin.Courses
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
        public CreateCourseInput Input { get; set; } = new();

        public List<SelectListItem> Users { get; set; } = new();

        public class CreateCourseInput
        {
            [Required(ErrorMessage = "Название курса обязательно")]
            [Display(Name = "Название курса")]
            public string Title { get; set; } = string.Empty;

            [Display(Name = "Описание")]
            public string? Description { get; set; }

            [Display(Name = "Автор")]
            public int? CreatedBy { get; set; }
        }

        public async Task OnGetAsync()
        {
            await LoadUsersAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadUsersAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            int? authorId = Input.CreatedBy;
    
            // Если пользователь преподаватель, он становится автором автоматически
            if (User.IsInRole("teacher"))
            {
                var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
                var currentUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
                authorId = currentUser?.Id;
                Console.WriteLine($"Преподаватель {currentUser?.FullName} (ID: {authorId}) создает курс");
            }

            var course = new Course
            {
                Title = Input.Title,
                Description = Input.Description,
                CreatedBy = authorId,
                CreatedAt = DateTime.Now
            };

            _context.Courses.Add(course);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }

        private async Task LoadUsersAsync()
        {
            // Для преподавателя не показываем выбор автора
            if (User.IsInRole("teacher"))
            {
                Users = new List<SelectListItem>();
                return;
            }
    
            Users = await _context.Users
                .Where(u => u.Role != null && u.Role.RoleName == "teacher")
                .Select(u => new SelectListItem
                {
                    Value = u.Id.ToString(),
                    Text = u.FullName ?? u.Email ?? "Без имени"
                })
                .ToListAsync();
        }
    }
}
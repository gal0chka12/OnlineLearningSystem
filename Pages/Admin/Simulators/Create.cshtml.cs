using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;

namespace OnlineLearningSystem.Pages.Admin.Simulators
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
        public CreateSimulatorInput Input { get; set; } = new();

        public List<SelectListItem> Courses { get; set; } = new();

        public class CreateSimulatorInput
        {
            [Required(ErrorMessage = "Название тренажера обязательно")]
            [Display(Name = "Название тренажера")]
            public string Title { get; set; } = string.Empty;

            [Display(Name = "Описание")]
            public string? Description { get; set; }

            [Required(ErrorMessage = "Выберите курс")]
            [Display(Name = "Курс")]
            public int CourseId { get; set; }
        }

        public async Task OnGetAsync()
        {
            await LoadCoursesAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadCoursesAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var simulator = new Simulator
            {
                Title = Input.Title,
                Description = Input.Description,
                CourseId = Input.CourseId
            };

            _context.Simulators.Add(simulator);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }

        private async Task LoadCoursesAsync()
        {
            Courses = await _context.Courses
                .Select(c => new SelectListItem
                {
                    Value = c.Id.ToString(),
                    Text = c.Title ?? "Без названия"
                })
                .ToListAsync();
        }
    }
}
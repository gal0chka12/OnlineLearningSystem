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
    public class EditModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public EditModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        [BindProperty]
        public EditSimulatorInput Input { get; set; } = new();

        public List<SelectListItem> Courses { get; set; } = new();

        public class EditSimulatorInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Название тренажера обязательно")]
            [Display(Name = "Название тренажера")]
            public string Title { get; set; } = string.Empty;

            [Display(Name = "Описание")]
            public string? Description { get; set; }

            [Required(ErrorMessage = "Выберите курс")]
            [Display(Name = "Курс")]
            public int CourseId { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var simulator = await _context.Simulators.FindAsync(id);
            if (simulator == null)
            {
                return NotFound();
            }

            Input.Id = simulator.Id;
            Input.Title = simulator.Title ?? "";
            Input.Description = simulator.Description;
            Input.CourseId = simulator.CourseId ?? 0;

            await LoadCoursesAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            await LoadCoursesAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var simulator = await _context.Simulators.FindAsync(Input.Id);
            if (simulator == null)
            {
                return NotFound();
            }

            simulator.Title = Input.Title;
            simulator.Description = Input.Description;
            simulator.CourseId = Input.CourseId;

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
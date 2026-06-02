using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;

namespace OnlineLearningSystem.Pages.Admin.Simulators
{
    [Authorize(Roles = "admin,manager,teacher")]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public List<SimulatorViewModel> Simulators { get; set; } = new();

        public async Task OnGetAsync()
        {
            Simulators = await _context.Simulators
                .Include(s => s.Course)
                .Select(s => new SimulatorViewModel
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    CourseId = s.CourseId ?? 0,
                    CourseTitle = s.Course != null ? s.Course.Title : "Без курса"
                })
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var simulator = await _context.Simulators
                .Include(s => s.SimulatorResults)
                .FirstOrDefaultAsync(s => s.Id == id);

            if (simulator != null)
            {
                _context.SimulatorResults.RemoveRange(simulator.SimulatorResults);
                _context.Simulators.Remove(simulator);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage();
        }
    }
}
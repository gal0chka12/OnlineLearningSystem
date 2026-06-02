using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;

namespace OnlineLearningSystem.Pages.Admin
{
    [Authorize(Roles = "admin")]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public int UsersCount { get; set; }
        public int CoursesCount { get; set; }
        public int LessonsCount { get; set; }
        public int TestsCount { get; set; }
        public int TestResultsCount { get; set; }
        public int SimulatorsCount { get; set; } 
        public int LogsCount { get; set; }

        public async Task OnGetAsync()
        {
            UsersCount = await _context.Users.CountAsync();
            CoursesCount = await _context.Courses.CountAsync();
            LessonsCount = await _context.Lessons.CountAsync();
            TestsCount = await _context.Tests.CountAsync();
            TestResultsCount = await _context.TestResults.CountAsync();
            SimulatorsCount = await _context.Simulators.CountAsync(); 
            LogsCount = await _context.UserLogs.CountAsync();
        }
    }
}
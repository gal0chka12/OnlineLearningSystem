using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.Linq;

namespace OnlineLearningSystem.Pages.Admin
{
    [Authorize(Roles = "admin")]
    public class LogsModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public LogsModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public List<UserLog> Logs { get; set; } = new();
        public int TotalCount { get; set; }
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 50;
        public int TotalPages => (int)Math.Ceiling(TotalCount / (double)PageSize);

        [BindProperty(SupportsGet = true)]
        public string? FilterAction { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? FilterUser { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? DateFrom { get; set; }

        [BindProperty(SupportsGet = true)]
        public DateTime? DateTo { get; set; }

        public async Task OnGetAsync(int page = 1)
        {
            CurrentPage = page;

            var query = _context.UserLogs
                .Include(l => l.User)
                .AsQueryable();

            // Применяем фильтры
            if (!string.IsNullOrEmpty(FilterAction))
            {
                query = query.Where(l => l.ActionType == FilterAction);
            }

            if (!string.IsNullOrEmpty(FilterUser))
            {
                query = query.Where(l => (l.User != null && l.User.Email != null && l.User.Email.Contains(FilterUser)) ||
                                         (l.UserName != null && l.UserName.Contains(FilterUser)));
            }

            if (DateFrom.HasValue)
            {
                query = query.Where(l => l.CreatedAt >= DateFrom.Value);
            }

            if (DateTo.HasValue)
            {
                query = query.Where(l => l.CreatedAt <= DateTo.Value);
            }

            TotalCount = await query.CountAsync();

            Logs = await query
                .OrderByDescending(l => l.CreatedAt)
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();
        }
    }
}
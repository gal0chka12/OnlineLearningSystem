using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using Microsoft.AspNetCore.Mvc; 

namespace OnlineLearningSystem.Pages.Admin.Users
{
    [Authorize(Roles = "admin,manager")]
    public class IndexModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public List<UserViewModel> Users { get; set; } = new();
        public int CurrentPage { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public int TotalPages { get; set; }
        public int TotalUsers { get; set; }

        public async Task OnGetAsync([FromQuery] int page = 1)
        {
            CurrentPage = page;
    
            TotalUsers = await _context.Users.CountAsync();
            TotalPages = (int)Math.Ceiling(TotalUsers / (double)PageSize);
    
            if (CurrentPage < 1) CurrentPage = 1;
            if (CurrentPage > TotalPages && TotalPages > 0) CurrentPage = TotalPages;

            Users = await _context.Users
                .Include(u => u.Role)
                .OrderBy(u => u.Id)
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .Select(u => new UserViewModel
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    RoleName = u.Role != null ? u.Role.RoleName : "Не назначена",
                    CreatedAt = u.CreatedAt
                })
                .ToListAsync();
        }

        public async Task<IActionResult> OnPostDeleteAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user != null)
            {
                _context.Users.Remove(user);
                await _context.SaveChangesAsync();
            }
            return RedirectToPage();
        }
    }
}
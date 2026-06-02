using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.Services;
using System.Security.Claims;

namespace OnlineLearningSystem.Pages
{
    public class LogoutModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public LogoutModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> OnGet()
        {
            // Получаем пользователя для логирования
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            
            if (user != null)
            {
                var logService = new LogService(_context, HttpContext.RequestServices.GetService<IHttpContextAccessor>());
                await logService.LogLogoutAsync(user.Id, user.FullName ?? user.Email ?? "Неизвестно");
            }
            
            await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
            return RedirectToPage("/Index");
        }
    }
}
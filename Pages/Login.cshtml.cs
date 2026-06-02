using OnlineLearningSystem.ViewModels;
using OnlineLearningSystem.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using OnlineLearningSystem.Services;

namespace OnlineLearningSystem.Pages
{
    public class LoginModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly PasswordService _passwordService; // Добавлено

        public LoginModel(OnlineLearningSystemContext context, PasswordService passwordService) // Добавлен passwordService
        {
            _context = context;
            _passwordService = passwordService; // Добавлено
        }

        [BindProperty]
        public LoginViewModel LoginVM { get; set; } = new();

        public void OnGet()
        {
            if (User.Identity?.IsAuthenticated == true)
            {
                Response.Redirect("/Index");
            }
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _context.Users
                .Include(u => u.Role)
                .FirstOrDefaultAsync(u => u.Email == LoginVM.Email);

            // Исправлено: теперь проверяем пароль через PasswordService
            if (user == null || !_passwordService.VerifyPassword(LoginVM.Password, user.PasswordHash ?? ""))
            {
                ModelState.AddModelError(string.Empty, "Неверный email или пароль.");
                return Page();
            }

            // Логируем успешный вход
            var logService = new LogService(_context, HttpContext.RequestServices.GetService<IHttpContextAccessor>());
            await logService.LogLoginAsync(user.Id, user.FullName ?? user.Email ?? "Неизвестно");

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.Name, user.FullName ?? user.Email ?? ""),
                new Claim(ClaimTypes.Email, user.Email ?? ""),
                new Claim(ClaimTypes.Role, user.Role?.RoleName ?? "User")
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
            var authProperties = new AuthenticationProperties
            {
                IsPersistent = LoginVM.RememberMe,
                ExpiresUtc = LoginVM.RememberMe ? DateTimeOffset.UtcNow.AddDays(30) : (DateTimeOffset?)null
            };

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity),
                authProperties);

            return RedirectToPage("/Index");
        }
    }
}
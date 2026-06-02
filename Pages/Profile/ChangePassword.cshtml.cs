using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using System.Security.Claims;
using OnlineLearningSystem.Services;

namespace OnlineLearningSystem.Pages.Profile
{
    [Authorize]
    public class ChangePasswordModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly PasswordService _passwordService;

        public ChangePasswordModel(OnlineLearningSystemContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        [BindProperty]
        public ChangePasswordViewModel Input { get; set; } = new();

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                return NotFound();
            }

            // Проверяем текущий пароль
            if (!_passwordService.VerifyPassword(Input.CurrentPassword, user.PasswordHash ?? ""))
            {
                ModelState.AddModelError("Input.CurrentPassword", "Неверный текущий пароль");
                return Page();
            }

            // Обновляем пароль
            user.PasswordHash = _passwordService.HashPassword(Input.NewPassword);
            await _context.SaveChangesAsync();

            TempData["SuccessMessage"] = "Пароль успешно изменен";
            return RedirectToPage("Index");
        }
    }
}
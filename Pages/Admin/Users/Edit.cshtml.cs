using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;
using OnlineLearningSystem.Services;

namespace OnlineLearningSystem.Pages.Admin.Users
{
    [Authorize(Roles = "admin,manager")]
    public class EditModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly PasswordService _passwordService;

        public EditModel(OnlineLearningSystemContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        [BindProperty]
        public EditUserInput Input { get; set; } = new();

        public List<Role> Roles { get; set; } = new();

        public class EditUserInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "ФИО обязательно")]
            [Display(Name = "ФИО")]
            public string FullName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email обязателен")]
            [EmailAddress(ErrorMessage = "Некорректный email")]
            public string Email { get; set; } = string.Empty;

            [DataType(DataType.Password)]
            [Display(Name = "Новый пароль (оставьте пустым, если не хотите менять)")]
            public string? NewPassword { get; set; }

            [Required(ErrorMessage = "Роль обязательна")]
            [Display(Name = "Роль")]
            public int RoleId { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            Input.Id = user.Id;
            Input.FullName = user.FullName ?? "";
            Input.Email = user.Email ?? "";
            Input.RoleId = user.RoleId ?? 0;

            Roles = await _context.Roles.ToListAsync();
            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Roles = await _context.Roles.ToListAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var user = await _context.Users.FindAsync(Input.Id);
            if (user == null)
            {
                return NotFound();
            }

            // Проверяем, не занят ли email другим пользователем
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == Input.Email && u.Id != Input.Id);
            if (existingUser != null)
            {
                ModelState.AddModelError("Input.Email", "Этот email уже используется другим пользователем");
                return Page();
            }

            user.FullName = Input.FullName;
            user.Email = Input.Email;
            user.RoleId = Input.RoleId;

            // Если ввели новый пароль, обновляем
            if (!string.IsNullOrWhiteSpace(Input.NewPassword))
            {
                user.PasswordHash = _passwordService.HashPassword(Input.NewPassword);
            }

            await _context.SaveChangesAsync();
            return RedirectToPage("Index");
        }
    }
}
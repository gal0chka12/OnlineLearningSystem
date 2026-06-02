using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;
using OnlineLearningSystem.Services;


namespace OnlineLearningSystem.Pages.Admin.Users
{
    [Authorize(Roles = "admin")]
    public class CreateModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly PasswordService _passwordService;

        public CreateModel(OnlineLearningSystemContext context, PasswordService passwordService)
        {
            _context = context;
            _passwordService = passwordService;
        }

        [BindProperty]
        public CreateUserInput Input { get; set; } = new();

        public List<Role> Roles { get; set; } = new();

        public class CreateUserInput
        {
            [Required(ErrorMessage = "ФИО обязательно")]
            [Display(Name = "ФИО")]
            public string FullName { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email обязателен")]
            [EmailAddress(ErrorMessage = "Некорректный email")]
            public string Email { get; set; } = string.Empty;

            [Required(ErrorMessage = "Пароль обязателен")]
            [DataType(DataType.Password)]
            [MinLength(6, ErrorMessage = "Пароль должен быть не менее 6 символов")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "Роль обязательна")]
            [Display(Name = "Роль")]
            public int RoleId { get; set; }
        }

        public async Task OnGetAsync()
        {
            Roles = await _context.Roles.ToListAsync();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            Roles = await _context.Roles.ToListAsync();

            if (!ModelState.IsValid)
            {
                return Page();
            }

            // Проверяем, нет ли уже пользователя с таким email
            var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == Input.Email);
            if (existingUser != null)
            {
                ModelState.AddModelError("Input.Email", "Пользователь с таким email уже существует");
                return Page();
            }

            var user = new User
            {
                FullName = Input.FullName,
                Email = Input.Email,
                PasswordHash = _passwordService.HashPassword(Input.Password),
                RoleId = Input.RoleId,
                CreatedAt = DateTime.Now
            };

            _context.Users.Add(user);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index");
        }
    }
}
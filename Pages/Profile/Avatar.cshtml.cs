using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.Security.Claims;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace OnlineLearningSystem.Pages.Profile
{
    [Authorize]
    public class AvatarModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly IWebHostEnvironment _environment;

        public AvatarModel(OnlineLearningSystemContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        public User? CurrentUser { get; set; }

        [BindProperty]
        public IFormFile? AvatarFile { get; set; }

        public async Task<IActionResult> OnGetAsync()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            CurrentUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (CurrentUser == null)
            {
                return NotFound();
            }

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                return NotFound();
            }

            if (AvatarFile != null && AvatarFile.Length > 0)
            {
                // Проверяем расширение файла
                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
                var fileExtension = Path.GetExtension(AvatarFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("AvatarFile", "Неподдерживаемый формат. Разрешены: jpg, jpeg, png, gif");
                    return Page();
                }

                // Проверяем размер (максимум 2 МБ)
                if (AvatarFile.Length > 2 * 1024 * 1024)
                {
                    ModelState.AddModelError("AvatarFile", "Файл слишком большой. Максимальный размер: 2 МБ");
                    return Page();
                }

                // Удаляем старую аватарку, если есть
                if (!string.IsNullOrEmpty(user.AvatarPath))
                {
                    var oldFilePath = Path.Combine(_environment.WebRootPath, user.AvatarPath.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // Создаем уникальное имя файла
                var fileName = $"avatar_{user.Id}_{Guid.NewGuid()}{fileExtension}";
                var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "avatars");
                
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await AvatarFile.CopyToAsync(stream);
                }

                user.AvatarPath = "/uploads/avatars/" + fileName;
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Аватар успешно загружен";
            }

            return RedirectToPage("Index");
        }

        public async Task<IActionResult> OnPostDeleteAsync()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                return NotFound();
            }

            if (!string.IsNullOrEmpty(user.AvatarPath))
            {
                var filePath = Path.Combine(_environment.WebRootPath, user.AvatarPath.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                user.AvatarPath = null;
                await _context.SaveChangesAsync();

                TempData["SuccessMessage"] = "Аватар удален";
            }

            return RedirectToPage("Index");
        }
    }
}
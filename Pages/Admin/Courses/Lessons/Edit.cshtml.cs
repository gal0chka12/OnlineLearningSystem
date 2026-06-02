using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace OnlineLearningSystem.Pages.Admin.Courses.Lessons
{
    [Authorize(Roles = "admin,manager,teacher")]
    public class EditModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly IWebHostEnvironment _environment;

        public EditModel(OnlineLearningSystemContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public EditLessonInput Input { get; set; } = new();

        public string CourseTitle { get; set; } = string.Empty;
        public int CourseId { get; set; }
        public string? CurrentVideoUrl { get; set; }

        public class EditLessonInput
        {
            public int Id { get; set; }

            [Required(ErrorMessage = "Название урока обязательно")]
            [Display(Name = "Название урока")]
            public string Title { get; set; } = string.Empty;

            [Display(Name = "Текст урока")]
            public string? Content { get; set; }

            [Display(Name = "Ссылка на видео (YouTube)")]
            public string? VideoUrl { get; set; }

            [Display(Name = "Загрузить новое видео")]
            public IFormFile? VideoFile { get; set; }

            public bool DeleteVideo { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int id)
        {
            var lesson = await _context.Lessons
                .Include(l => l.Course)
                .FirstOrDefaultAsync(l => l.Id == id);

            if (lesson == null)
            {
                return NotFound();
            }

            CourseId = lesson.CourseId ?? 0;
            CourseTitle = lesson.Course?.Title ?? "Без названия";
            CurrentVideoUrl = lesson.VideoUrl;

            Input.Id = lesson.Id;
            Input.Title = lesson.Title ?? "";
            Input.Content = lesson.Content;
            Input.VideoUrl = lesson.VideoUrl;

            return Page();
        }

        public async Task<IActionResult> OnPostAsync()
        {
            var lesson = await _context.Lessons.FindAsync(Input.Id);
            if (lesson == null)
            {
                return NotFound();
            }

            CourseId = lesson.CourseId ?? 0;

            if (!ModelState.IsValid)
            {
                var course = await _context.Courses.FindAsync(CourseId);
                CourseTitle = course?.Title ?? "Без названия";
                CurrentVideoUrl = lesson.VideoUrl;
                return Page();
            }

            // Обновляем основные поля
            lesson.Title = Input.Title;
            lesson.Content = Input.Content;

            // Обработка удаления видео
            if (Input.DeleteVideo && !string.IsNullOrEmpty(lesson.VideoUrl))
            {
                // Удаляем файл с сервера, если это локальное видео
                if (lesson.VideoUrl.StartsWith("/uploads/"))
                {
                    var filePath = Path.Combine(_environment.WebRootPath, lesson.VideoUrl.TrimStart('/'));
                    if (System.IO.File.Exists(filePath))
                    {
                        System.IO.File.Delete(filePath);
                    }
                }
                lesson.VideoUrl = null;
            }

            // Обработка загрузки нового видео
            if (Input.VideoFile != null && Input.VideoFile.Length > 0)
            {
                // Удаляем старое видео, если оно было
                if (!string.IsNullOrEmpty(lesson.VideoUrl) && lesson.VideoUrl.StartsWith("/uploads/"))
                {
                    var oldFilePath = Path.Combine(_environment.WebRootPath, lesson.VideoUrl.TrimStart('/'));
                    if (System.IO.File.Exists(oldFilePath))
                    {
                        System.IO.File.Delete(oldFilePath);
                    }
                }

                // Проверяем расширение файла
                var allowedExtensions = new[] { ".mp4", ".webm", ".ogg", ".mov", ".avi", ".mkv" };
                var fileExtension = Path.GetExtension(Input.VideoFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("Input.VideoFile", "Неподдерживаемый формат видео");
                    return Page();
                }

                // Создаем уникальное имя файла
                var fileName = Guid.NewGuid().ToString() + fileExtension;
                var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "videos");
                
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Input.VideoFile.CopyToAsync(stream);
                }

                lesson.VideoUrl = "/uploads/videos/" + fileName;
            }
            else if (!string.IsNullOrEmpty(Input.VideoUrl) && !Input.VideoUrl.StartsWith("/uploads/"))
            {
                // Если указана новая YouTube-ссылка
                lesson.VideoUrl = Input.VideoUrl;
            }

            await _context.SaveChangesAsync();

            return RedirectToPage("Index", new { courseId = CourseId });
        }
    }
}
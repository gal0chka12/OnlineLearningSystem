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
    public class CreateModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly IWebHostEnvironment _environment;

        public CreateModel(OnlineLearningSystemContext context, IWebHostEnvironment environment)
        {
            _context = context;
            _environment = environment;
        }

        [BindProperty]
        public CreateLessonInput Input { get; set; } = new();

        public string CourseTitle { get; set; } = string.Empty;
        public int CourseId { get; set; }

        public class CreateLessonInput
        {
            [Required(ErrorMessage = "Название урока обязательно")]
            [Display(Name = "Название урока")]
            public string Title { get; set; } = string.Empty;

            [Display(Name = "Текст урока")]
            public string? Content { get; set; }

            [Display(Name = "Ссылка на видео (YouTube)")]
            public string? VideoUrl { get; set; }

            [Display(Name = "Загрузить видео")]
            public IFormFile? VideoFile { get; set; }
        }

        public async Task<IActionResult> OnGetAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                return NotFound();
            }

            CourseId = courseId;
            CourseTitle = course.Title ?? "Без названия";

            return Page();
        }

        public async Task<IActionResult> OnPostAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                return NotFound();
            }

            CourseId = courseId;
            CourseTitle = course.Title ?? "Без названия";

            if (!ModelState.IsValid)
            {
                return Page();
            }

            var lesson = new Lesson
            {
                Title = Input.Title,
                Content = Input.Content,
                CourseId = courseId
            };

            // Обработка загруженного видео
            if (Input.VideoFile != null && Input.VideoFile.Length > 0)
            {
                // Проверяем расширение файла
                var allowedExtensions = new[] { ".mp4", ".webm", ".ogg", ".mov", ".avi", ".mkv" };
                var fileExtension = Path.GetExtension(Input.VideoFile.FileName).ToLowerInvariant();
                
                if (!allowedExtensions.Contains(fileExtension))
                {
                    ModelState.AddModelError("Input.VideoFile", "Неподдерживаемый формат видео. Разрешены: mp4, webm, ogg, mov, avi, mkv");
                    return Page();
                }

                // Проверяем размер файла (максимум 500 МБ)
                if (Input.VideoFile.Length > 500 * 1024 * 1024)
                {
                    ModelState.AddModelError("Input.VideoFile", "Файл слишком большой. Максимальный размер: 500 МБ");
                    return Page();
                }

                // Создаем уникальное имя файла
                var fileName = Guid.NewGuid().ToString() + fileExtension;
                var uploadPath = Path.Combine(_environment.WebRootPath, "uploads", "videos");
                
                // Создаем папку, если её нет
                if (!Directory.Exists(uploadPath))
                {
                    Directory.CreateDirectory(uploadPath);
                }

                var filePath = Path.Combine(uploadPath, fileName);

                // Сохраняем файл
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await Input.VideoFile.CopyToAsync(stream);
                }

                // Сохраняем путь к файлу в базе данных
                lesson.VideoUrl = "/uploads/videos/" + fileName;
            }
            else if (!string.IsNullOrEmpty(Input.VideoUrl))
            {
                // Сохраняем ссылку на YouTube
                lesson.VideoUrl = Input.VideoUrl;
            }

            _context.Lessons.Add(lesson);
            await _context.SaveChangesAsync();

            return RedirectToPage("Index", new { courseId });
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.Services;
using System.ComponentModel.DataAnnotations;
using OfficeOpenXml;

namespace OnlineLearningSystem.Pages.Admin
{
    [Authorize(Roles = "admin")]
    public class ExportModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly ExportService _exportService;

        public ExportModel(OnlineLearningSystemContext context, ExportService exportService)
        {
            _context = context;
            _exportService = exportService;
        }

        [BindProperty]
        public ExportInput Input { get; set; } = new();

        public class ExportInput
        {
            [Required]
            [Display(Name = "Тип данных")]
            public string DataType { get; set; } = "Users";

            [Required]
            [Display(Name = "Формат")]
            public string Format { get; set; } = "Excel";

            [Display(Name = "Дата с")]
            public DateTime? DateFrom { get; set; }

            [Display(Name = "Дата по")]
            public DateTime? DateTo { get; set; }
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostAsync()
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return Page();
                }

                byte[] fileBytes;
                string fileName;
                string contentType = "text/csv";

                switch (Input.DataType)
                {
                    case "Users":
                        var users = await _context.Users
                            .Include(u => u.Role)
                            .Select(u => new
                            {
                                u.Id,
                                u.FullName,
                                u.Email,
                                Role = u.Role != null ? u.Role.RoleName : "",
                                u.CreatedAt
                            })
                            .ToListAsync();

                        var userHeaders = new Dictionary<string, string>
                        {
                            { "Id", "ID" },
                            { "FullName", "ФИО" },
                            { "Email", "Email" },
                            { "Role", "Роль" },
                            { "CreatedAt", "Дата регистрации" }
                        };

                        fileBytes = _exportService.ExportToCsv(users, userHeaders);
                        fileName = $"users_{DateTime.Now:yyyyMMddHHmm}.csv";
                        break;

                    case "Courses":
                        var courses = await _context.Courses
                            .Include(c => c.CreatedByNavigation)
                            .Select(c => new
                            {
                                c.Id,
                                c.Title,
                                c.Description,
                                Author = c.CreatedByNavigation != null ? c.CreatedByNavigation.FullName : "",
                                LessonsCount = c.Lessons.Count,
                                TestsCount = c.Tests.Count,
                                c.CreatedAt
                            })
                            .ToListAsync();

                        var courseHeaders = new Dictionary<string, string>
                        {
                            { "Id", "ID" },
                            { "Title", "Название" },
                            { "Description", "Описание" },
                            { "Author", "Автор" },
                            { "LessonsCount", "Уроков" },
                            { "TestsCount", "Тестов" },
                            { "CreatedAt", "Дата создания" }
                        };

                        fileBytes = _exportService.ExportToCsv(courses, courseHeaders);
                        fileName = $"courses_{DateTime.Now:yyyyMMddHHmm}.csv";
                        break;

                    case "TestResults":
                        var query = _context.TestResults
                            .Include(tr => tr.User)
                            .Include(tr => tr.Test)
                                .ThenInclude(t => t != null ? t.Course : null)
                            .AsQueryable();

                        if (Input.DateFrom.HasValue)
                        {
                            query = query.Where(tr => tr.CompletedAt >= Input.DateFrom.Value);
                        }

                        if (Input.DateTo.HasValue)
                        {
                            query = query.Where(tr => tr.CompletedAt <= Input.DateTo.Value);
                        }

                        var results = await query
                            .Select(tr => new
                            {
                                tr.Id,
                                User = tr.User != null ? tr.User.FullName ?? tr.User.Email : "",
                                Test = tr.Test != null ? tr.Test.Title : "",
                                Course = tr.Test != null && tr.Test.Course != null ? tr.Test.Course.Title : "",
                                tr.Score,
                                tr.Passed,
                                tr.CompletedAt,
                                tr.AttemptNumber
                            })
                            .ToListAsync();

                        var resultHeaders = new Dictionary<string, string>
                        {
                            { "Id", "ID" },
                            { "User", "Пользователь" },
                            { "Test", "Тест" },
                            { "Course", "Курс" },
                            { "Score", "Баллы" },
                            { "Passed", "Пройдено" },
                            { "CompletedAt", "Дата" },
                            { "AttemptNumber", "Попытка" }
                        };

                        fileBytes = _exportService.ExportToCsv(results, resultHeaders);
                        fileName = $"test_results_{DateTime.Now:yyyyMMddHHmm}.csv";
                        break;

                    default:
                        return Page();
                }

                return File(fileBytes, contentType, fileName);
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = $"Ошибка при экспорте: {ex.Message}";
                return Page();
            }
        }
    }
}
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using System.Linq;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace OnlineLearningSystem.Pages.Public.Courses
{
    [Authorize]
    public class AllModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;
        private const int PageSize = 9; // Количество курсов на странице

        public AllModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public List<CourseViewModel> Courses { get; set; } = new();
        public List<string> Categories { get; set; } = new();
        public List<string> Levels { get; set; } = new();

        [BindProperty(SupportsGet = true)]
        public string? SearchString { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? CategoryFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? LevelFilter { get; set; }

        [BindProperty(SupportsGet = true)]
        public string? SortOrder { get; set; }

        [BindProperty(SupportsGet = true)]
        public int CurrentPage { get; set; } = 1;

        public int TotalPages { get; set; }
        public int TotalCourses { get; set; }

        public async Task OnGetAsync()
        {
            // Получаем все курсы
            var coursesQuery = _context.Courses
                .Include(c => c.CreatedByNavigation)
                .Include(c => c.Lessons)
                .Include(c => c.Tests)
                .AsQueryable();

            // Получаем список уникальных категорий и уровней для фильтров
            Categories = await _context.Courses
                .Where(c => c.Category != null)
                .Select(c => c.Category!)
                .Distinct()
                .ToListAsync();

            Levels = await _context.Courses
                .Where(c => c.Level != null)
                .Select(c => c.Level!)
                .Distinct()
                .ToListAsync();

            // Применяем фильтр по поиску
            if (!string.IsNullOrEmpty(SearchString))
            {
                coursesQuery = coursesQuery.Where(c => 
                    (c.Title != null && c.Title.Contains(SearchString)) ||
                    (c.Description != null && c.Description.Contains(SearchString)));
            }

            // Применяем фильтр по категории
            if (!string.IsNullOrEmpty(CategoryFilter))
            {
                coursesQuery = coursesQuery.Where(c => c.Category == CategoryFilter);
            }

            // Применяем фильтр по уровню
            if (!string.IsNullOrEmpty(LevelFilter))
            {
                coursesQuery = coursesQuery.Where(c => c.Level == LevelFilter);
            }

            // Применяем сортировку
            coursesQuery = SortOrder switch
            {
                "title_asc" => coursesQuery.OrderBy(c => c.Title),
                "title_desc" => coursesQuery.OrderByDescending(c => c.Title),
                "rating_desc" => coursesQuery.OrderByDescending(c => c.Rating),
                "students_desc" => coursesQuery.OrderByDescending(c => c.StudentsCount),
                "newest" => coursesQuery.OrderByDescending(c => c.CreatedAt),
                "oldest" => coursesQuery.OrderBy(c => c.CreatedAt),
                _ => coursesQuery.OrderByDescending(c => c.CreatedAt)
            };

            // Получаем общее количество курсов после фильтрации
            TotalCourses = await coursesQuery.CountAsync();
            TotalPages = (int)Math.Ceiling(TotalCourses / (double)PageSize);

            // Корректируем текущую страницу
            if (CurrentPage < 1) CurrentPage = 1;
            if (CurrentPage > TotalPages && TotalPages > 0) CurrentPage = TotalPages;

            // Применяем пагинацию
            var courses = await coursesQuery
                .Skip((CurrentPage - 1) * PageSize)
                .Take(PageSize)
                .ToListAsync();

            Courses = courses.Select(c => new CourseViewModel
            {
                Id = c.Id,
                Title = c.Title ?? "Без названия",
                Description = c.Description,
                Category = c.Category,
                Level = c.Level,
                Rating = c.Rating ?? 0,
                StudentsCount = c.StudentsCount ?? 0,
                LessonsCount = c.Lessons?.Count ?? 0,
                TestsCount = c.Tests?.Count ?? 0,
                AuthorName = c.CreatedByNavigation?.FullName ?? "Не указан",
                CreatedAt = c.CreatedAt
            }).ToList();
        }
    }
}
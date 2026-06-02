using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.ViewModels;
using System.Security.Claims;

namespace OnlineLearningSystem.Pages.Public.Courses
{
    [Authorize]
    public class ReviewsModel : PageModel
    {
        private readonly OnlineLearningSystemContext _context;

        public ReviewsModel(OnlineLearningSystemContext context)
        {
            _context = context;
        }

        public CourseReviewViewModel Reviews { get; set; } = new();

        [BindProperty]
        public int UserRating { get; set; }

        [BindProperty]
        public string? ReviewText { get; set; }

        [BindProperty]
        public string? Pros { get; set; }

        [BindProperty]
        public string? Cons { get; set; }

        public async Task<IActionResult> OnGetAsync(int courseId)
        {
            var course = await _context.Courses.FindAsync(courseId);
            if (course == null)
            {
                return NotFound();
            }

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            Reviews.CourseId = course.Id;
            Reviews.CourseTitle = course.Title;

            // Получаем все оценки курса
            var ratings = await _context.CourseRatings
                .Where(r => r.CourseId == courseId)
                .ToListAsync();

            Reviews.TotalRatings = ratings.Count;
            Reviews.AverageRating = ratings.Any() ? ratings.Average(r => r.Rating) : 0;

            // Распределение оценок
            for (int i = 1; i <= 5; i++)
            {
                Reviews.RatingDistribution[i] = ratings.Count(r => r.Rating == i);
            }

            // Получаем отзывы
            var reviews = await _context.CourseReviews
                .Include(r => r.User)
                .Where(r => r.CourseId == courseId)
                .OrderByDescending(r => r.CreatedAt)
                .ToListAsync();

            Reviews.Reviews = reviews.Select(r => new ReviewViewModel
            {
                Id = r.Id,
                UserName = r.User?.FullName ?? r.User?.Email ?? "Аноним",
                UserAvatar = r.User?.AvatarPath,
                Rating = ratings.FirstOrDefault(rt => rt.UserId == r.UserId)?.Rating ?? 0,
                ReviewText = r.ReviewText,
                Pros = r.Pros,
                Cons = r.Cons,
                CreatedAt = r.CreatedAt,
                CanEdit = user != null && r.UserId == user.Id
            }).ToList();

            // Проверяем, оценивал ли текущий пользователь
            if (user != null)
            {
                var userRating = ratings.FirstOrDefault(r => r.UserId == user.Id);
                Reviews.UserRating = new UserRatingViewModel
                {
                    HasRated = userRating != null,
                    Rating = userRating?.Rating ?? 0
                };
            }

            return Page();
        }

        public async Task<IActionResult> OnPostRateAsync(int courseId)
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                return NotFound();
            }

            var existingRating = await _context.CourseRatings
                .FirstOrDefaultAsync(r => r.CourseId == courseId && r.UserId == user.Id);

            if (existingRating != null)
            {
                existingRating.Rating = UserRating;
                existingRating.UpdatedAt = DateTime.Now;
            }
            else
            {
                var rating = new CourseRating
                {
                    CourseId = courseId,
                    UserId = user.Id,
                    Rating = UserRating,
                    CreatedAt = DateTime.Now
                };
                _context.CourseRatings.Add(rating);
            }

            await _context.SaveChangesAsync();
            return RedirectToPage(new { courseId });
        }

        public async Task<IActionResult> OnPostReviewAsync(int courseId)
        {
            if (string.IsNullOrWhiteSpace(ReviewText))
            {
                ModelState.AddModelError("ReviewText", "Текст отзыва обязателен");
                return RedirectToPage(new { courseId });
            }

            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                return NotFound();
            }

            var review = new CourseReview
            {
                CourseId = courseId,
                UserId = user.Id,
                ReviewText = ReviewText,
                Pros = Pros,
                Cons = Cons,
                CreatedAt = DateTime.Now
            };

            _context.CourseReviews.Add(review);
            await _context.SaveChangesAsync();

            return RedirectToPage(new { courseId });
        }

        public async Task<IActionResult> OnPostDeleteReviewAsync(int reviewId, int courseId)
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);

            if (user == null)
            {
                return NotFound();
            }

            var review = await _context.CourseReviews
                .FirstOrDefaultAsync(r => r.Id == reviewId && r.UserId == user.Id);

            if (review != null)
            {
                _context.CourseReviews.Remove(review);
                await _context.SaveChangesAsync();
            }

            return RedirectToPage(new { courseId });
        }
    }
}
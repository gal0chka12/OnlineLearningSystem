using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.Services;
using OnlineLearningSystem.ViewModels;
using System.Security.Claims;

namespace OnlineLearningSystem.Pages.Notifications
{
    [Authorize]
    public class IndexModel : PageModel
    {
        private readonly NotificationService _notificationService;
        private readonly OnlineLearningSystemContext _context;

        public IndexModel(NotificationService notificationService, OnlineLearningSystemContext context)
        {
            _notificationService = notificationService;
            _context = context;
        }

        public List<NotificationViewModel> Notifications { get; set; } = new();
        public int UnreadCount { get; set; }

        public async Task OnGetAsync()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            
            if (user != null)
            {
                var notifications = await _notificationService.GetUserNotificationsAsync(user.Id, 50);
                UnreadCount = await _notificationService.GetUnreadCountAsync(user.Id);
                
                Notifications = notifications.Select(n => new NotificationViewModel
                {
                    Id = n.Id,
                    Title = n.Title,
                    Message = n.Message,
                    Type = n.Type,
                    IsRead = n.IsRead,
                    CreatedAt = n.CreatedAt,
                    Link = n.Link
                }).ToList();
            }
        }

        public async Task<IActionResult> OnPostMarkAsReadAsync(int id)
        {
            await _notificationService.MarkAsReadAsync(id);
            return RedirectToPage();
        }

        public async Task<IActionResult> OnPostMarkAllAsReadAsync()
        {
            var userEmail = User.FindFirst(ClaimTypes.Email)?.Value;
            var user = await _context.Users.FirstOrDefaultAsync(u => u.Email == userEmail);
            
            if (user != null)
            {
                await _notificationService.MarkAllAsReadAsync(user.Id);
            }
            
            return RedirectToPage();
        }
    }
}
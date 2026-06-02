using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using System.Security.Claims;

namespace OnlineLearningSystem.Services
{
    public class LogService
    {
        private readonly OnlineLearningSystemContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public LogService(OnlineLearningSystemContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task LogAsync(
            int userId, 
            string userName, 
            string actionType, 
            string entityType, 
            int? entityId = null, 
            string? details = null)
        {
            var httpContext = _httpContextAccessor.HttpContext;
            var ipAddress = httpContext?.Connection.RemoteIpAddress?.ToString();
            var userAgent = httpContext?.Request.Headers["User-Agent"].ToString();

            var log = new UserLog
            {
                UserId = userId,
                UserName = userName,
                ActionType = actionType,
                EntityType = entityType,
                EntityId = entityId,
                Details = details,
                IpAddress = ipAddress,
                UserAgent = userAgent,
                CreatedAt = DateTime.Now
            };

            _context.UserLogs.Add(log);
            await _context.SaveChangesAsync();
        }

        public async Task LogLoginAsync(int userId, string userName)
        {
            await LogAsync(userId, userName, "Login", "System");
        }

        public async Task LogLogoutAsync(int userId, string userName)
        {
            await LogAsync(userId, userName, "Logout", "System");
        }

        public async Task LogViewAsync(int userId, string userName, string entityType, int entityId, string details)
        {
            await LogAsync(userId, userName, "View", entityType, entityId, details);
        }

        public async Task LogCreateAsync(int userId, string userName, string entityType, int entityId, string details)
        {
            await LogAsync(userId, userName, "Create", entityType, entityId, details);
        }

        public async Task LogUpdateAsync(int userId, string userName, string entityType, int entityId, string details)
        {
            await LogAsync(userId, userName, "Update", entityType, entityId, details);
        }

        public async Task LogDeleteAsync(int userId, string userName, string entityType, int entityId, string details)
        {
            await LogAsync(userId, userName, "Delete", entityType, entityId, details);
        }
    }
}
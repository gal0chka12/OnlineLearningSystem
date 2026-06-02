using System.Security.Claims;

namespace OnlineLearningSystem.Utilities
{
    public static class RoleHelper
    {
        // Названия ролей в системе (соответствуют базе данных)
        public const string Admin = "admin";
        public const string Analyst = "analyst";
        public const string Manager = "manager";
        public const string Teacher = "teacher";
        public const string Student = "user";

        // Роли, которые НЕ МОГУТ проходить курсы
        private static readonly string[] NonLearningRoles = new[] { Analyst };

        // Проверка, может ли пользователь проходить курсы
        public static bool CanLearn(ClaimsPrincipal user)
        {
            foreach (var role in NonLearningRoles)
            {
                if (user.IsInRole(role))
                    return false;
            }
            return true;
        }

        // Проверка, является ли пользователь администратором
        public static bool IsAdmin(ClaimsPrincipal user) => user.IsInRole(Admin);

        // Проверка, является ли пользователь аналитиком
        public static bool IsAnalyst(ClaimsPrincipal user) => user.IsInRole(Analyst);

        // Проверка, может ли пользователь управлять контентом (админ, менеджер, преподаватель)
        public static bool CanManageContent(ClaimsPrincipal user)
        {
            return user.IsInRole(Admin) || user.IsInRole(Manager) || user.IsInRole(Teacher);
        }

        // Проверка, может ли пользователь редактировать конкретный курс (только автор или админ)
        public static bool CanEditCourse(ClaimsPrincipal user, int courseAuthorId, int currentUserId)
        {
            if (user.IsInRole(Admin))
                return true;
            if (user.IsInRole(Teacher) && courseAuthorId == currentUserId)
                return true;
            return false;
        }
    }
}
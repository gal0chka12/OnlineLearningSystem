using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models;
using OnlineLearningSystem.Services;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace OnlineLearningSystem.Scripts
{
    public class HashPasswords
    {
        public static async Task Run()
        {
            // Настройка подключения к БД
            var optionsBuilder = new DbContextOptionsBuilder<OnlineLearningSystemContext>();
            optionsBuilder.UseSqlServer("Server=.\\SQLEXPRESS;Database=OnlineLearningSystem;Trusted_Connection=True;TrustServerCertificate=True");
            
            using var context = new OnlineLearningSystemContext(optionsBuilder.Options);
            var passwordService = new PasswordService();

            // Получаем всех пользователей
            var users = await context.Users.ToListAsync();
            
            Console.WriteLine($"Найдено пользователей: {users.Count}");
            
            int updatedCount = 0;
            
            foreach (var user in users)
            {
                // Проверяем, не захеширован ли уже пароль (BCrypt хеш начинается с $2)
                if (!string.IsNullOrEmpty(user.PasswordHash) && !user.PasswordHash.StartsWith("$2"))
                {
                    var oldPassword = user.PasswordHash;
                    user.PasswordHash = passwordService.HashPassword(oldPassword);
                    updatedCount++;
                    Console.WriteLine($"Обновлен пароль для {user.Email}");
                }
            }
            
            if (updatedCount > 0)
            {
                await context.SaveChangesAsync();
                Console.WriteLine($"Обновлено {updatedCount} паролей");
            }
            else
            {
                Console.WriteLine("Все пароли уже захешированы");
            }
        }
    }
}
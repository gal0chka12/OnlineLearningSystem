using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.EntityFrameworkCore;
using OnlineLearningSystem.Models; // Подставьте своё пространство имён
using Microsoft.AspNetCore.Http.Features;
using OnlineLearningSystem.Services;

var builder = WebApplication.CreateBuilder(args);

// Добавление контекста базы данных
builder.Services.AddDbContext<OnlineLearningSystemContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// Добавление аутентификации с куками
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Login"; // Путь к странице входа
        options.AccessDeniedPath = "/AccessDenied"; // Путь при отказе в доступе
    });

builder.Services.AddAuthorization(); // Добавляем авторизацию

// Добавление MVC или Razor Pages (в зависимости от проекта)
builder.Services.AddRazorPages(); // Если у вас Razor Pages
// builder.Services.AddControllersWithViews(); // Если MVC
builder.Services.AddScoped<NotificationService>();
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<LogService>();
builder.Services.AddScoped<ExportService>();
builder.Services.AddScoped<PasswordService>();
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication(); // ВАЖНО: перед UseAuthorization
app.UseAuthorization();
app.UseSession();

app.MapRazorPages(); // или app.MapControllers() для MVC

app.Run();

builder.Services.Configure<FormOptions>(options =>
{
    options.ValueLengthLimit = int.MaxValue;
    options.MultipartBodyLengthLimit = 500 * 1024 * 1024; // 500 МБ
});

# Инструкция по установке платформы обучения ИКМО

## 1. Системные требования

- **ОС:** Windows Server 2019/2022, Windows 10/11 Pro
- **Процессор:** 2 ядра, **RAM:** 4 ГБ, **HDD:** 10 ГБ
- **БД:** Microsoft SQL Server 2019/2022 или Express
- **.NET Runtime:** 9.0
- **Браузеры:** Chrome, Edge, Safari, Яндекс (последние версии)

## 2. Установка необходимого ПО

### 2.1. .NET 9.0 SDK
1. Скачайте с https://dotnet.microsoft.com/download/dotnet/9.0
2. Запустите установщик
3. Проверьте: `dotnet --version`

### 2.2. SQL Server Express
1. Скачайте с https://www.microsoft.com/ru-ru/sql-server/sql-server-downloads
2. Выберите **"Basic"** установку
3. Установите **SQL Server Management Studio (SSMS)**

### 2.3. Visual Studio Code
1. Скачайте с https://code.visualstudio.com/download
2. Установите расширение **"C# Dev Kit"**

## 3. Подготовка базы данных

### 3.1. Создание базы данных
В SSMS выполните:
```sql
CREATE DATABASE OnlineLearningSystem;
GO
3.2. Создание таблиц
Роли:

sql
CREATE TABLE Roles (Id INT PRIMARY KEY IDENTITY(1,1), RoleName NVARCHAR(50) NOT NULL);
INSERT INTO Roles (RoleName) VALUES ('admin'), ('analyst'), ('manager'), ('teacher'), ('student');
Пользователи:

sql
CREATE TABLE Users (
    Id INT PRIMARY KEY IDENTITY(1,1),
    FullName NVARCHAR(200) NULL,
    Email NVARCHAR(200) NULL,
    PasswordHash NVARCHAR(500) NULL,
    RoleId INT NULL,
    CreatedAt DATETIME NULL,
    AvatarPath NVARCHAR(500) NULL,
    FOREIGN KEY (RoleId) REFERENCES Roles(Id)
);
Курсы:

sql
CREATE TABLE Courses (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(500) NULL,
    Description NVARCHAR(MAX) NULL,
    CreatedBy INT NULL,
    CreatedAt DATETIME NULL,
    Category NVARCHAR(100) NULL,
    Level NVARCHAR(50) NULL,
    Rating FLOAT NULL DEFAULT 0,
    StudentsCount INT NULL DEFAULT 0,
    FOREIGN KEY (CreatedBy) REFERENCES Users(Id)
);
Уроки:

sql
CREATE TABLE Lessons (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CourseId INT NULL,
    Title NVARCHAR(500) NULL,
    Content NVARCHAR(MAX) NULL,
    VideoUrl NVARCHAR(500) NULL,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE
);
Тесты:

sql
CREATE TABLE Tests (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CourseId INT NULL,
    Title NVARCHAR(500) NULL,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE
);
Вопросы и ответы:

sql
CREATE TABLE Questions (
    Id INT PRIMARY KEY IDENTITY(1,1),
    TestId INT NULL,
    QuestionText NVARCHAR(MAX) NULL,
    FOREIGN KEY (TestId) REFERENCES Tests(Id) ON DELETE CASCADE
);

CREATE TABLE Answers (
    Id INT PRIMARY KEY IDENTITY(1,1),
    QuestionId INT NULL,
    AnswerText NVARCHAR(MAX) NULL,
    IsCorrect BIT NULL,
    FOREIGN KEY (QuestionId) REFERENCES Questions(Id) ON DELETE CASCADE
);
Результаты тестов:

sql
CREATE TABLE TestResults (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NULL,
    TestId INT NULL,
    Score INT NULL,
    Passed BIT NULL,
    CompletedAt DATETIME NULL,
    AttemptNumber INT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (TestId) REFERENCES Tests(Id)
);
Прогресс уроков:

sql
CREATE TABLE LessonProgress (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    LessonId INT NOT NULL,
    CompletedAt DATETIME NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    FOREIGN KEY (LessonId) REFERENCES Lessons(Id) ON DELETE CASCADE
);
Уведомления:

sql
CREATE TABLE Notifications (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Message NVARCHAR(1000) NOT NULL,
    Type NVARCHAR(50) NOT NULL,
    IsRead BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL,
    Link NVARCHAR(500) NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
Тренажеры:

sql
CREATE TABLE Simulators (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CourseId INT NULL,
    Title NVARCHAR(500) NULL,
    Description NVARCHAR(MAX) NULL,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id)
);

CREATE TABLE SimulatorResults (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NULL,
    SimulatorId INT NULL,
    Score INT NULL,
    CompletedAt DATETIME NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id),
    FOREIGN KEY (SimulatorId) REFERENCES Simulators(Id)
);
Оценки и отзывы:

sql
CREATE TABLE CourseRatings (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CourseId INT NOT NULL,
    UserId INT NOT NULL,
    Rating INT NOT NULL CHECK (Rating >= 1 AND Rating <= 5),
    CreatedAt DATETIME NOT NULL,
    UpdatedAt DATETIME NULL,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE,
    CONSTRAINT UK_CourseRating_User UNIQUE (CourseId, UserId)
);

CREATE TABLE CourseReviews (
    Id INT PRIMARY KEY IDENTITY(1,1),
    CourseId INT NOT NULL,
    UserId INT NOT NULL,
    ReviewText NVARCHAR(1000) NOT NULL,
    Pros NVARCHAR(500) NULL,
    Cons NVARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL,
    UpdatedAt DATETIME NULL,
    FOREIGN KEY (CourseId) REFERENCES Courses(Id) ON DELETE CASCADE,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
Логи:

sql
CREATE TABLE UserLogs (
    Id INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    UserName NVARCHAR(200) NULL,
    ActionType NVARCHAR(50) NOT NULL,
    EntityType NVARCHAR(50) NOT NULL,
    EntityId INT NULL,
    Details NVARCHAR(1000) NULL,
    IpAddress NVARCHAR(50) NULL,
    UserAgent NVARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL,
    FOREIGN KEY (UserId) REFERENCES Users(Id) ON DELETE CASCADE
);
3.3. Создание тестового администратора
sql
INSERT INTO Users (FullName, Email, PasswordHash, RoleId, CreatedAt)
VALUES ('Администратор', 'admin@ikmo.ru', 'admin123', 
        (SELECT Id FROM Roles WHERE RoleName = 'admin'), GETDATE());
4. Развертывание приложения
4.1. Клонирование проекта
bash
git clone [URL репозитория]
cd OnlineLearningSystem
4.2. Настройка строки подключения
В файле appsettings.json:

json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.\\SQLEXPRESS;Database=OnlineLearningSystem;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=true"
  }
}
4.3. Восстановление и сборка
bash
dotnet restore
dotnet build
4.4. Запуск
bash
dotnet run
Приложение доступно по адресу: http://localhost:5110

4.5. Публикация (для продакшена)
bash
dotnet publish -c Release -o ./publish
5. Проверка работоспособности
Откройте http://localhost:5110

Войдите под администратором:

Email: admin@ikmo.ru

Пароль: admin123

Создайте тестовый курс

Проверьте работу всех разделов
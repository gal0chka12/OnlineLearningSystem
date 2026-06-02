# 1. Этап сборки: берем образ с .NET SDK и собираем проект
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# Копируем файлы проекта и восстанавливаем зависимости
COPY *.csproj ./
RUN dotnet restore

# Копируем весь остальной код и собираем приложение
COPY . ./
RUN dotnet publish -c Release -o out

# 2. Этап запуска: берем чистый образ с ASP.NET Runtime
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/out .

# Настройки для Render
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "OnlineLearningSystem.dll"]
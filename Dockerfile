# Стадия сборки
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Копируем файл проекта и восстанавливаем зависимости
COPY ["ASD.csproj", "./"]
RUN dotnet restore "ASD.csproj"

# Копируем исходный код и собираем
COPY . .
RUN dotnet build "ASD.csproj" -c Release -o /app/build

# Стадия публикации
FROM build AS publish
RUN dotnet publish "ASD.csproj" -c Release -o /app/publish

# Стадия запуска
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app

# Создаём папку для базы данных (SQLite)
RUN mkdir -p /app/data

# Копируем готовые файлы из стадии публикации
COPY --from=publish /app/publish .

# Открываем порт
EXPOSE 8080

# Переменные среды
ENV ASPNETCORE_URLS=http://*:8080
ENV ASPNETCORE_ENVIRONMENT=Production

# Точка входа
ENTRYPOINT ["dotnet", "ASD.dll"]
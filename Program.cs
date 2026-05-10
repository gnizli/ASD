using Microsoft.EntityFrameworkCore;
using AutoSalon.WebApi.Data;
using AutoSalon.WebApi.Models;
using AutoSalon.WebApi.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AutoSalonContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IDataService, DataService>();

var app = builder.Build();

// Асинхронная инициализация БД (стабильно для Docker/SQLite)
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AutoSalonContext>();

    // 1. Создаём БД асинхронно
    await db.Database.EnsureCreatedAsync();

    // 2. Небольшая задержка для снятия блокировок SQLite в Docker
    await Task.Delay(200);

    try
    {
        // 3. Проверяем наличие данных асинхронно
        bool hasData = await db.Clients.AnyAsync();

        if (!hasData)
        {
            Console.WriteLine(">>> Заполняем БД тестовыми данными...");

            var client1 = new Client { FullName = "Иван Иванов", Phone = "+79001112233", Email = "ivan@mail.ru", Address = "Москва" };
            var client2 = new Client { FullName = "Петр Петров", Phone = "+79004445566", Email = "petr@mail.ru", Address = "СПб" };
            var client3 = new Client { FullName = "Анна Сидорова", Phone = "+79007778899", Email = "anna@mail.ru", Address = "Казань" };

            db.Clients.AddRange(client1, client2, client3);
            await db.SaveChangesAsync();

            var car1 = new Car { Brand = "Toyota", Model = "Camry", Year = 2022, VIN = "JT2BF22KX12345678", ClientId = client1.Id };
            var car2 = new Car { Brand = "BMW", Model = "X5", Year = 2021, VIN = "WBAFG910X0L123456", ClientId = client2.Id };
            var car3 = new Car { Brand = "Hyundai", Model = "Solaris", Year = 2023, VIN = "TMAH351CAJK123456", ClientId = client3.Id };

            db.Cars.AddRange(car1, car2, car3);
            await db.SaveChangesAsync();

            db.ServiceAppointments.AddRange(
                new ServiceAppointment { Date = DateTime.Now.AddDays(3), Description = "Замена масла", Status = "Запланировано", CarId = car1.Id },
                new ServiceAppointment { Date = DateTime.Now.AddDays(5), Description = "Диагностика", Status = "Запланировано", CarId = car2.Id },
                new ServiceAppointment { Date = DateTime.Now.AddDays(-1), Description = "Шиномонтаж", Status = "Выполнено", CarId = car3.Id }
            );
            await db.SaveChangesAsync();
            Console.WriteLine("✅ Тестовые данные успешно добавлены!");
        }
        else
        {
            Console.WriteLine("ℹ️ База данных уже содержит данные. Пропускаем заполнение.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"⚠️ Ошибка при инициализации БД: {ex.Message}");
        Console.WriteLine("Приложение продолжит работу без тестовых данных.");
    }
}

app.MapGet("/", () => "AutoSalon API v1.0 \nEndpoints:\n- /api/appointments\n- /api/config");

app.MapGet("/api/appointments", async (AutoSalonContext db, IDataService dataService) =>
{
    var appointments = await db.ServiceAppointments
        .Include(a => a.Car)
        .ThenInclude(c => c.Client)
        .OrderByDescending(a => a.Date)
        .ToListAsync();

    return Results.Ok(dataService.FormatAppointments(appointments));
});

app.MapGet("/api/config", (IConfiguration config) =>
{
    return Results.Ok(new
    {
        AppName = config["AppSettings:AppName"] ?? "AutoSalon",
        Version = config["AppSettings:Version"] ?? "1.0.0",
        MaxItems = config["AppSettings:MaxAppointments"] ?? "100"
    });
});

app.Run();
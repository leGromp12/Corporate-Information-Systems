using Microsoft.EntityFrameworkCore;
using StudentPerformanceSignalR.Data;
using StudentPerformanceSignalR.Hubs;
using StudentPerformanceSignalR.Services;

namespace StudentPerformanceSignalR;

public static class JournalSetup
{
    // Основний сервер і автоматична перевірка використовують той самий хаб.
    public static void AddJournal(this IServiceCollection services, Action<DbContextOptionsBuilder> configure)
    {
        services.AddDbContextFactory<StudentPerformanceContext>(configure);
        services.AddScoped<JournalService>();
        services.AddSignalR();
    }

    public static void MapJournal(this WebApplication app)
    {
        // Вебінтерфейс і хаб працюють на одному порту. Не приймаємо запити
        // зі сторонніх сайтів, зокрема прямі спроби відкрити WebSocket.
        app.Use(async (ctx, next) =>
        {
            if (ctx.Request.Path.StartsWithSegments("/hubs") &&
                ctx.Request.Headers.TryGetValue("Origin", out var origin) &&
                !string.Equals(origin.ToString(), $"{ctx.Request.Scheme}://{ctx.Request.Host}",
                    StringComparison.OrdinalIgnoreCase))
            {
                ctx.Response.StatusCode = StatusCodes.Status403Forbidden;
                return;
            }
            await next();
        });
        app.UseDefaultFiles();
        app.UseStaticFiles();
        app.MapHub<JournalHub>("/hubs/journal");
    }
}

using JournalUI.Data;
using JournalUI.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace JournalUI;

public interface IJournalClipboard
{
    Task CopyAsync(string text);
}

public sealed record JournalMode(bool Demo);

public static class JournalSetup
{
    public const string DefaultConnection =
        @"Server=.\SQLEXPRESS;Database=StudentPerformance;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;Connect Timeout=8;";
    internal const string DemoConnection =
        "Data Source=Lab7;Mode=Memory;Cache=Shared;Foreign Keys=True;Pooling=False";

    // Перемикання режиму відбувається тільки під час запуску.
    public static void AddJournal(this IServiceCollection services, bool demo, string? sqlConnection = null)
    {
        var culture = System.Globalization.CultureInfo.GetCultureInfo("uk-UA");
        System.Globalization.CultureInfo.DefaultThreadCurrentCulture = culture;
        System.Globalization.CultureInfo.DefaultThreadCurrentUICulture = culture;
        services.AddSingleton(new JournalMode(demo));
        if (demo)
        {
            services.AddDbContextFactory<StudentPerformanceContext>(o => o.UseSqlite(DemoConnection));
            services.AddSingleton<DemoDatabase>();
        }
        else
        {
            services.AddDbContextFactory<StudentPerformanceContext>(o =>
                o.UseSqlServer(string.IsNullOrWhiteSpace(sqlConnection) ? DefaultConnection : sqlConnection));
        }
        services.AddScoped<JournalService>();
    }

    public static Task InitializeJournalAsync(this IServiceProvider provider) =>
        provider.GetService<DemoDatabase>()?.InitializeAsync() ?? Task.CompletedTask;
}

using Microsoft.EntityFrameworkCore;
using StudentPerformanceRazor.Data;
using StudentPerformanceRazor.Services;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorPages();
builder.Services.AddControllers();
builder.Services.AddDbContext<StudentPerformanceContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("StudentPerformance")));

// Сторінки та API обслуговує один локальний процес Kestrel.
// Для URL API беремо фактичний порт сервера, а не заголовок Host.
builder.Services.AddHttpContextAccessor();
builder.Services.AddHttpClient<JournalApi>((services, client) =>
{
    var context = services.GetRequiredService<IHttpContextAccessor>().HttpContext!;
    var port = context.Connection.LocalPort;
    client.BaseAddress = new Uri($"{context.Request.Scheme}://localhost:{port}/api/");
    client.Timeout = TimeSpan.FromSeconds(40);
}).ConfigurePrimaryHttpMessageHandler(() => new HttpClientHandler
{
    UseCookies = false, UseProxy = false, AllowAutoRedirect = false
});

var app = builder.Build();
// Числа у формах HTML мають крапку як десятковий роздільник.
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.InvariantCulture;
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("uk-UA");

app.UseExceptionHandler(error => error.Run(async context =>
{
    var log = context.RequestServices.GetRequiredService<ILoggerFactory>().CreateLogger("Journal");
    var ex = context.Features.Get<Microsoft.AspNetCore.Diagnostics.IExceptionHandlerFeature>()?.Error;
    log.LogError(ex, "Помилка обробки запиту");
    context.Response.StatusCode = 500;
    if (context.Request.Path.StartsWithSegments("/api"))
    {
        await context.Response.WriteAsJsonAsync(new { message = "Помилка сервера. Перевірте SQL Server та базу StudentPerformance." });
        return;
    }
    context.Response.ContentType = "text/html; charset=utf-8";
    await context.Response.WriteAsync("""
        <!doctype html><html lang="uk"><meta charset="utf-8"><title>Помилка журналу</title>
        <body style="font-family:system-ui;margin:8%"><h1>Не вдалося завантажити дані</h1>
        <p>Перевірте запуск SQLEXPRESS, базу StudentPerformance та підключення в appsettings.json.</p>
        <p>Подробиці дивіться у вікні сервера.</p><a href="/">Повернутися до журналу</a></body></html>
        """);
}));
app.UseStaticFiles();
app.UseRouting();
app.MapControllers();
app.MapRazorPages();
app.Run();

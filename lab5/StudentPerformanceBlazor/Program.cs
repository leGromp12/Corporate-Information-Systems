using Microsoft.EntityFrameworkCore;
using StudentPerformanceBlazor.Components;
using StudentPerformanceBlazor.Data;
using StudentPerformanceBlazor.Services;
using System.Globalization;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

var connection = builder.Configuration.GetConnectionString("StudentPerformance")
    ?? throw new InvalidOperationException("Немає рядка підключення StudentPerformance.");
builder.Services.AddDbContextFactory<StudentPerformanceContext>(options =>
    options.UseSqlServer(connection));
builder.Services.AddScoped<JournalService>();

var app = builder.Build();
CultureInfo.DefaultThreadCurrentCulture = CultureInfo.GetCultureInfo("uk-UA");
CultureInfo.DefaultThreadCurrentUICulture = CultureInfo.GetCultureInfo("uk-UA");

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
app.Run();

using JournalUI;
using Microsoft.JSInterop;
using CheckJournal;

// Доступ до SQL Server можливий лише через окремий режим читання.
if (args is ["--sql-check"])
{
    Environment.ExitCode = await SqlCheck.RunAsync();
    return;
}

bool preview = args.Contains("--preview");
var builder = WebApplication.CreateBuilder(Array.Empty<string>());
builder.Logging.SetMinimumLevel(LogLevel.Warning);
builder.WebHost.UseUrls("http://localhost:5188");
builder.WebHost.UseStaticWebAssets();
builder.Services.AddJournal(demo: true);
builder.Services.AddScoped<IJournalClipboard, PreviewClipboard>();
builder.Services.AddRazorComponents().AddInteractiveServerComponents();

await using var app = builder.Build();
await app.Services.InitializeJournalAsync();
if (!preview)
{
    await using var scope = app.Services.CreateAsyncScope();
    await Checks.RunAsync(scope.ServiceProvider);
    return;
}

app.UseAntiforgery();
app.MapStaticAssets();
app.MapRazorComponents<Preview>().AddInteractiveServerRenderMode();
Console.WriteLine("Перегляд компонентів журналу на http://localhost:5188. Завершіть роботу через Ctrl+C.");
await app.RunAsync();

internal sealed class PreviewClipboard(IJSRuntime js) : IJournalClipboard
{
    public Task CopyAsync(string text) => js.InvokeVoidAsync("navigator.clipboard.writeText", text).AsTask();
}

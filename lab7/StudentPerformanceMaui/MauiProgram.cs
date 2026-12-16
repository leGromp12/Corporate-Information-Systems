using JournalUI;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Maui.ApplicationModel.DataTransfer;

namespace StudentPerformanceMaui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder.UseMauiApp<App>();
        builder.Services.AddMauiBlazorWebView();
        builder.Services.AddSingleton<IJournalClipboard, MauiClipboard>();

        // Звичайний запуск підключається до бази з лабораторної № 1.
        var demo = Environment.GetEnvironmentVariable("JOURNAL7_DEMO") == "1";
        var connection = Environment.GetEnvironmentVariable("JOURNAL7_SQL");
        builder.Services.AddJournal(demo, connection);
        builder.Services.AddSingleton<MainPage>();
        return builder.Build();
    }
}

// Доступ до системного буфера відбувається локально через .NET MAUI.
public sealed class MauiClipboard : IJournalClipboard
{
    public Task CopyAsync(string text) =>
        MainThread.InvokeOnMainThreadAsync(() => Clipboard.Default.SetTextAsync(text));
}

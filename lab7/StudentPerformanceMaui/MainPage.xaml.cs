using JournalUI;

namespace StudentPerformanceMaui;

public partial class MainPage : ContentPage
{
    private readonly JournalMode mode;
    public MainPage(JournalMode mode)
    {
        InitializeComponent();
        this.mode = mode;
    }

    private async void AboutClicked(object sender, EventArgs e)
    {
        var source = mode.Demo
            ? "Демонстраційна база SQLite. Після виходу навчальні дані зникнуть."
            : "Зміни зберігаються у базі StudentPerformance на SQL Server.";
        await DisplayAlertAsync("Успішність студентів", ".NET MAUI Blazor Hybrid\n\n" + source +
            "\n\nНатисніть на ПІБ, щоб переглянути результат, або на оцінку, щоб змінити її.", "Закрити");
    }
}

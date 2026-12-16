using Microsoft.Extensions.DependencyInjection;

namespace StudentPerformanceMaui;

public partial class App : Application
{
    private readonly IServiceProvider services;

    public App(IServiceProvider services)
    {
        InitializeComponent();
        this.services = services;
    }

    protected override Window CreateWindow(IActivationState? activationState) =>
        new Window(services.GetRequiredService<MainPage>())
        {
            Title = "Успішність студентів — Журнал",
            MinimumWidth = 800,
            MinimumHeight = 540
        };
}

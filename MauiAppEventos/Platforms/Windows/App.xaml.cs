using Microsoft.Maui;
using Microsoft.Maui.Hosting;

namespace MauiAppEventos.WinUI;

public partial class App : MauiWinUIApplication
{
    /// <summary>
    /// Initializes the singleton application object.  This is the first line of authored code
    /// executed, and as such is the logical equivalent of main() or WinMain().
    /// </summary>
    public App()
    {
        this.InitializeComponent();
    }

    // Esta é a linha que o erro estava pedindo! Ela conecta o Windows ao MauiProgram.
    protected override MauiApp CreateMauiApp() => MauiAppEventos.MauiProgram.CreateMauiApp();
}
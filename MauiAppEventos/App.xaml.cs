namespace MauiAppEventos;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Usamos NavigationPage no lugar do AppShell para facilitar a navegação
        MainPage = new NavigationPage(new MainPage());
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        var window = base.CreateWindow(activationState);

        window.Width = 400;
        window.Height = 600;

        return window;
    }
}
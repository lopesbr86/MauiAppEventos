using MauiAppEventos.Models;

namespace MauiAppEventos;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();

        // Associando os dados à Model
        BindingContext = new Evento();
    }

    private async void OnAvancarClicked(object sender, EventArgs e)
    {
        // Pegamos o objeto preenchido no BindingContext
        var eventoCadastrado = (Evento)BindingContext;

        // Navegamos para a página de resumo enviando o objeto
        await Navigation.PushAsync(new ResumoEvento(eventoCadastrado));
    }
}
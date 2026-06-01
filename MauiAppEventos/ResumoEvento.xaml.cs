using MauiAppEventos.Models;

namespace MauiAppEventos;

public partial class ResumoEvento : ContentPage
{
    // O construtor agora recebe o objeto 'Evento' que foi preenchido na tela anterior
    public ResumoEvento(Evento evento)
    {
        InitializeComponent();

        // Vincula o objeto recebido diretamente ao contexto de dados da página
        BindingContext = evento;
    }
}
using CommunityToolkit.Maui.Views;

namespace PagnanFitTraining.Maui.Popups;

public partial class AcoesExercicioPessoalPopup : Popup<string>
{
    public AcoesExercicioPessoalPopup(string nomeExercicio)
    {
        InitializeComponent();
        LabelTitulo.Text = nomeExercicio;
    }

    private async void OnAcaoTapped(object? sender, TappedEventArgs e)
    {
        await CloseAsync(e.Parameter as string);
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await CloseAsync(null);
    }
}

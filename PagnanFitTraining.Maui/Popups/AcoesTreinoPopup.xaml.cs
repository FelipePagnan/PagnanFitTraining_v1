using CommunityToolkit.Maui.Views;

namespace PagnanFitTraining.Maui.Popups;

public partial class AcoesTreinoPopup : Popup<string>
{
    public AcoesTreinoPopup(string nomeTreino, bool ehFavorito)
    {
        InitializeComponent();
        LabelTitulo.Text = nomeTreino;
        LabelFavoritar.Text = ehFavorito ? "Desfavoritar" : "Favoritar";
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

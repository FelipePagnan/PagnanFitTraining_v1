using CommunityToolkit.Maui.Views;

namespace PagnanFitTraining.Maui.Popups;

public partial class InfoPopup : Popup
{
    public InfoPopup(string titulo, string mensagem, string textoBotao = "OK")
    {
        InitializeComponent();
        LabelTitulo.Text = titulo;
        LabelMensagem.Text = mensagem;
        BotaoOk.Text = textoBotao;
    }

    private async void OnOkClicked(object? sender, EventArgs e)
    {
        await CloseAsync();
    }
}

using CommunityToolkit.Maui.Views;

namespace PagnanFitTraining.Maui.Popups;

/// <summary>
/// Popup reutilizável pra mensagens informativas (sucesso, erro, aviso) com
/// um único botão centralizado — substitui o Shell.Current.DisplayAlert
/// nativo, que no Windows não centraliza o botão sozinho.
/// </summary>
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

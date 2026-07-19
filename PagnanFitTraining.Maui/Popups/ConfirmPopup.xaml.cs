using CommunityToolkit.Maui.Views;

namespace PagnanFitTraining.Maui.Popups;

/// <summary>
/// Popup reutilizável de confirmação (Sim/Não, Confirmar/Cancelar, etc.) com
/// dois botões lado a lado do mesmo tamanho — substitui o
/// Shell.Current.DisplayAlert nativo de duas opções.
/// </summary>
public partial class ConfirmPopup : Popup<bool>
{
    public ConfirmPopup(string titulo, string mensagem, string textoConfirmar, string textoCancelar)
    {
        InitializeComponent();
        LabelTitulo.Text = titulo;
        LabelMensagem.Text = mensagem;
        BotaoConfirmar.Text = textoConfirmar;
        BotaoCancelar.Text = textoCancelar;
    }

    private async void OnConfirmarClicked(object? sender, EventArgs e)
    {
        await CloseAsync(true);
    }

    private async void OnCancelarClicked(object? sender, EventArgs e)
    {
        await CloseAsync(false);
    }
}

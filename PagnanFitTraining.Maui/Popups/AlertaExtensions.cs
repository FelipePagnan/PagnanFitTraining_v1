using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;

namespace PagnanFitTraining.Maui.Popups;

public static class AlertaExtensions
{
    public static async Task MostrarInfoAsync(this Shell shell, string titulo, string mensagem, string textoBotao = "OK")
    {
        var popup = new InfoPopup(titulo, mensagem, textoBotao);
        await shell.ShowPopupAsync(popup, PopupOptions.Empty, CancellationToken.None);
    }

    public static async Task<bool> MostrarConfirmacaoAsync(
        this Shell shell,
        string titulo,
        string mensagem,
        string textoConfirmar,
        string textoCancelar)
    {
        var popup = new ConfirmPopup(titulo, mensagem, textoConfirmar, textoCancelar);
        var resultado = await shell.ShowPopupAsync<bool>(popup, PopupOptions.Empty, CancellationToken.None);

        if (resultado.WasDismissedByTappingOutsideOfPopup)
            return false;

        return resultado.Result;
    }
}

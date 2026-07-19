using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;

namespace PagnanFitTraining.Maui.Popups;

/// <summary>
/// Substitui Shell.Current.DisplayAlert(...) em todo o app por popups
/// customizados nossos, que seguem a regra: 1 botão = centralizado,
/// 2 botões = lado a lado do mesmo tamanho.
/// </summary>
public static class AlertaExtensions
{
    public static async Task MostrarInfoAsync(this Shell shell, string titulo, string mensagem, string textoBotao = "OK")
    {
        var popup = new InfoPopup(titulo, mensagem, textoBotao);
        await shell.ShowPopupAsync(popup, PopupOptions.Empty, CancellationToken.None);
    }

    /// <returns>true se o usuário tocou no botão de confirmar, false caso contrário (incluindo tocar fora do popup).</returns>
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

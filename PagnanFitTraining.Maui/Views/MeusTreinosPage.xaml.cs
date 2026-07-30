using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Maui.Popups;
using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class MeusTreinosPage : ContentPage
{
    private readonly MeusTreinosViewModel _viewModel;

    public MeusTreinosPage(MeusTreinosViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        Loaded += async (_, _) => await _viewModel.CarregarAsync();
    }

    private async void OnTreinoTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Element { BindingContext: Treino treino })
            await _viewModel.SelecionarTreinoCommand.ExecuteAsync(treino);
    }

    private async void OnAbrirMenuClicked(object? sender, EventArgs e)
    {
        if (sender is not Button { BindingContext: Treino treino })
            return;

        var popup = new AcoesTreinoPopup(treino.Nome, treino.EhFavorito);
        var resultado = await this.ShowPopupAsync<string>(popup, PopupOptions.Empty, CancellationToken.None);

        if (resultado.WasDismissedByTappingOutsideOfPopup)
            return;

        switch (resultado.Result)
        {
            case "favoritar":
                await _viewModel.AlternarFavoritoAsync(treino);
                break;
            case "editar":
                await _viewModel.EditarAsync(treino);
                break;
            case "duplicar":
                await _viewModel.DuplicarAsync(treino);
                break;
            case "exportar":
                await _viewModel.ExportarAsync(treino);
                break;
            case "historico":
                await _viewModel.VerHistoricoAsync(treino);
                break;
            case "excluir":
                await _viewModel.ExcluirAsync(treino);
                break;
        }
    }
}

using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Maui.Popups;
using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class MeuTreinoDetalhePage : ContentPage
{
    private readonly MeuTreinoDetalheViewModel _viewModel;

    public MeuTreinoDetalhePage(MeuTreinoDetalheViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        Loaded += async (_, _) => await _viewModel.CarregarAsync();
    }

    private async void OnExecutarDiaClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: TreinoDia dia })
        {
            await Shell.Current.GoToAsync(
                $"{nameof(ExecutarTreinoPage)}?TreinoDiaId={dia.Id}");
        }
    }

    private async void OnAcoesClicked(object? sender, EventArgs e)
    {
        var treino = _viewModel.Treino;
        if (treino is null)
            return;

        var popup = new AcoesTreinoPopup(treino.Nome, treino.EhFavorito);
        var resultado = await this.ShowPopupAsync<string>(popup, PopupOptions.Empty, CancellationToken.None);

        if (resultado.WasDismissedByTappingOutsideOfPopup)
            return;

        switch (resultado.Result)
        {
            case "favoritar":
                _viewModel.AlternarFavoritoCommand.Execute(null);
                break;
            case "editar":
                _viewModel.EditarTreinoCommand.Execute(null);
                break;
            case "duplicar":
                _viewModel.DuplicarTreinoCommand.Execute(null);
                break;
            case "exportar":
                _viewModel.ExportarTreinoCommand.Execute(null);
                break;
            case "historico":
                _viewModel.VerHistoricoCommand.Execute(null);
                break;
            case "excluir":
                _viewModel.ExcluirTreinoCommand.Execute(null);
                break;
        }
    }
}

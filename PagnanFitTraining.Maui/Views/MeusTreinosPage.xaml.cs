using PagnanFitTraining.Core.Models;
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

    private async void OnTreinoSelecionado(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Treino treino)
            return;

        ListaTreinos.SelectedItem = null;

        await _viewModel.SelecionarTreinoCommand.ExecuteAsync(treino);
    }

    private async void OnFavoritarClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: Treino treino })
            await _viewModel.AlternarFavoritoAsync(treino);
    }
}

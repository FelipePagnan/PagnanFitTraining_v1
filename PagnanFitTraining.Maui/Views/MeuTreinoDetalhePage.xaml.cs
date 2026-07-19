using PagnanFitTraining.Core.Models;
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
}

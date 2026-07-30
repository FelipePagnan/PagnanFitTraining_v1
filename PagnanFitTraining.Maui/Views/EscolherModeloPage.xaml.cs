using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class EscolherModeloPage : ContentPage
{
    private readonly EscolherModeloViewModel _viewModel;

    public EscolherModeloPage(EscolherModeloViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        Loaded += async (_, _) => await _viewModel.CarregarAsync();
    }

    private async void OnModeloTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Element { BindingContext: ModeloCardItem item })
            await _viewModel.SelecionarModeloAsync(item.Modelo);
    }

    private void OnNivelChipTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Element { BindingContext: ChipFiltro chip })
            _viewModel.SelecionarNivelCommand.Execute(chip);
    }
}

using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class EscolherCategoriaPage : ContentPage
{
    private readonly EscolherCategoriaViewModel _viewModel;

    public EscolherCategoriaPage(EscolherCategoriaViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    private async void OnOpcaoSelecionada(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not OpcaoEscolha opcao)
            return;

        ListaOpcoes.SelectedItem = null;

        await _viewModel.SelecionarAsync(opcao);
    }
}

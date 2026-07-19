using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class EscolherObjetivoPage : ContentPage
{
    private readonly EscolherObjetivoViewModel _viewModel;

    public EscolherObjetivoPage(EscolherObjetivoViewModel viewModel)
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

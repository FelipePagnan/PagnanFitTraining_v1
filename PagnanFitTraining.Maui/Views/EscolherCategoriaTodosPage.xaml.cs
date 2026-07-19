using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class EscolherCategoriaTodosPage : ContentPage
{
    private readonly EscolherCategoriaTodosViewModel _viewModel;

    public EscolherCategoriaTodosPage(EscolherCategoriaTodosViewModel viewModel)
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

using PagnanFitTraining.Core.Models;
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

    private async void OnModeloSelecionado(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not ModeloTreino modelo)
            return;

        // Limpa a seleção para o usuário poder clicar de novo no mesmo item depois
        ListaModelos.SelectedItem = null;

        await _viewModel.SelecionarModeloAsync(modelo);
    }

    private void OnGrupoTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Element { BindingContext: NivelHeaderItem grupo })
            _viewModel.AlternarGrupo(grupo);
    }
}

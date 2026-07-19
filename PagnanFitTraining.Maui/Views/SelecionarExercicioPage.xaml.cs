using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class SelecionarExercicioPage : ContentPage
{
    private readonly SelecionarExercicioViewModel _viewModel;

    public SelecionarExercicioPage(SelecionarExercicioViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        Loaded += async (_, _) => await _viewModel.CarregarAsync();
    }

    private async void OnExercicioSelecionado(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Exercicio exercicio)
            return;

        ListaExercicios.SelectedItem = null;

        await _viewModel.SelecionarAsync(exercicio);
    }

    private void OnGrupoTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Element { BindingContext: GrupoHeaderItem grupo })
            _viewModel.AlternarGrupo(grupo);
    }
}

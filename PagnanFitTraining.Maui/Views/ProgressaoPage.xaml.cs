using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class ProgressaoPage : ContentPage
{
    private readonly ProgressaoViewModel _viewModel;
    private bool _jaCarregou;

    public ProgressaoPage(ProgressaoViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        Loaded += async (_, _) =>
        {
            if (_jaCarregou)
                return;

            _jaCarregou = true;
            await _viewModel.CarregarAsync();
        };
    }

    private async void OnExercicioSelecionado(object? sender, SelectionChangedEventArgs e)
    {
        if (e.CurrentSelection.FirstOrDefault() is not Exercicio exercicio)
            return;

        ListaExercicios.SelectedItem = null;

        await _viewModel.SelecionarExercicioAsync(exercicio);
    }
}

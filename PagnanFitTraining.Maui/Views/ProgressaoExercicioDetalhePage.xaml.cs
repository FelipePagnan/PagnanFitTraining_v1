using PagnanFitTraining.Maui.Controls;
using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class ProgressaoExercicioDetalhePage : ContentPage
{
    private readonly ProgressaoExercicioDetalheViewModel _viewModel;
    private bool _jaCarregou;

    public ProgressaoExercicioDetalhePage(ProgressaoExercicioDetalheViewModel viewModel)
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

            if (_viewModel.TemGrafico)
            {
                GraficoView.Drawable = new GraficoLinhaDrawable(_viewModel.PontosGrafico);
                GraficoView.Invalidate();
            }
        };
    }
}

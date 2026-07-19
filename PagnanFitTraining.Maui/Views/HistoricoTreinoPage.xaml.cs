using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class HistoricoTreinoPage : ContentPage
{
    private readonly HistoricoTreinoViewModel _viewModel;
    private bool _jaCarregou;

    public HistoricoTreinoPage(HistoricoTreinoViewModel viewModel)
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
}

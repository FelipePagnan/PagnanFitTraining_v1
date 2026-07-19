using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class ModeloTreinoDetalhePage : ContentPage
{
    private readonly ModeloTreinoDetalheViewModel _viewModel;

    public ModeloTreinoDetalhePage(ModeloTreinoDetalheViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        Loaded += async (_, _) => await _viewModel.CarregarAsync();
    }
}

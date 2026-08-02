using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class ExecutarTreinoPage : ContentPage
{
    private readonly ExecutarTreinoViewModel _viewModel;
    private bool _jaCarregou;

    public ExecutarTreinoPage(ExecutarTreinoViewModel viewModel)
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

    private async void OnConcluidoTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Element { BindingContext: ItemExecucaoViewModel item })
        {
            item.Concluido = !item.Concluido;

            await _viewModel.SalvarItemAsync(item);

            if (item.Concluido)
                _viewModel.IniciarDescanso();
        }
    }

    private async void OnCampoAlterado(object? sender, FocusEventArgs e)
    {
        if (sender is Entry { BindingContext: ItemExecucaoViewModel item })
            await _viewModel.SalvarItemAsync(item);
    }
}

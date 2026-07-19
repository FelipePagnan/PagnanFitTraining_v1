using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class HomePage : ContentPage
{
    private readonly HomeViewModel _viewModel;

    public HomePage(HomeViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        // Lição aprendida com a tela de Perfil: usar Loaded, não OnAppearing,
        // para evitar navegação/trabalho assíncrono cedo demais no ciclo de vida da página.
        Loaded += async (_, _) => await _viewModel.CarregarAsync();
    }
}

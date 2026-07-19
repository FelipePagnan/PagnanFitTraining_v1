using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class PerfilPage : ContentPage
{
    private readonly PerfilViewModel _viewModel;

    public PerfilPage(PerfilViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        // Usamos o evento Loaded (não OnAppearing) porque no Windows a navegação
        // disparada cedo demais, durante o próprio carregamento da página, pode
        // derrubar o app com um crash nativo silencioso no WinUI.
        Loaded += async (_, _) => await _viewModel.VerificarUsuarioExistenteAsync();
    }
}

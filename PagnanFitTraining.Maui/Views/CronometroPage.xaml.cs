using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class CronometroPage : ContentPage
{
    private readonly CronometroViewModel _viewModel;

    public CronometroPage(CronometroViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }
}

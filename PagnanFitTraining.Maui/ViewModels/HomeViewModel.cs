using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PagnanFitTraining.Core.Interfaces;

namespace PagnanFitTraining.Maui.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    private readonly ISessaoUsuarioService _sessaoUsuarioService;

    [ObservableProperty]
    private string nomeUsuario = string.Empty;

    public HomeViewModel(ISessaoUsuarioService sessaoUsuarioService)
    {
        _sessaoUsuarioService = sessaoUsuarioService;
    }

    public async Task CarregarAsync()
    {
        var usuario = await _sessaoUsuarioService.ObterUsuarioAtualAsync();
        NomeUsuario = usuario?.Nome ?? string.Empty;
    }

    [RelayCommand]
    private async Task AbrirUsarTreinoMontadoAsync()
    {
        await Shell.Current.GoToAsync(nameof(Views.EscolherCategoriaPage));
    }

    [RelayCommand]
    private async Task AbrirCriarTreinoAsync()
    {
        await Shell.Current.GoToAsync(nameof(Views.CriarTreinoPage));
    }

    [RelayCommand]
    private async Task AbrirMeusTreinosAsync()
    {
        await Shell.Current.GoToAsync(nameof(Views.MeusTreinosPage));
    }

    [RelayCommand]
    private async Task AbrirProgressaoAsync()
    {
        await Shell.Current.GoToAsync(nameof(Views.ProgressaoPage));
    }
}

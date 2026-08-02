using System.Linq;
using CommunityToolkit.Maui;
using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Views;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Maui.Popups;
using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class SelecionarExercicioPage : ContentPage
{
    private const string OpcaoNovoGrupo = "+ Outro grupo...";

    private readonly SelecionarExercicioViewModel _viewModel;

    public SelecionarExercicioPage(SelecionarExercicioViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        Loaded += async (_, _) => await _viewModel.CarregarAsync();
    }

    private void OnChipTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Element { BindingContext: ChipFiltro chip })
            _viewModel.SelecionarChipCommand.Execute(chip);
    }

    private async void OnExercicioTapped(object? sender, TappedEventArgs e)
    {
        if (sender is Element { BindingContext: Exercicio exercicio })
            await _viewModel.SelecionarAsync(exercicio);
    }

    private async void OnAdicionarExercicioClicked(object? sender, EventArgs e)
    {
        var (nome, grupo) = await PedirNomeEGrupoAsync("Novo exercício pessoal", nomeInicial: null);
        if (nome is null || grupo is null)
            return;

        var erro = await _viewModel.CriarExercicioPessoalAsync(nome, grupo);
        if (erro is not null)
            await Shell.Current.MostrarInfoAsync("Não foi possível adicionar", erro);
    }

    private async void OnAcoesPessoalClicked(object? sender, EventArgs e)
    {
        if (sender is not Button button || button.BindingContext is not Exercicio exercicio)
            return;

        if (!exercicio.EhPersonalizado)
            return;

        var popup = new AcoesExercicioPessoalPopup(exercicio.Nome);
        var resultado = await Shell.Current.ShowPopupAsync<string>(popup, PopupOptions.Empty, CancellationToken.None);
        if (resultado.WasDismissedByTappingOutsideOfPopup)
            return;

        switch (resultado.Result)
        {
            case "editar":
                await EditarExercicioAsync(exercicio);
                break;
            case "excluir":
                await ExcluirExercicioAsync(exercicio);
                break;
        }
    }

    private async Task EditarExercicioAsync(Exercicio exercicio)
    {
        var (nome, grupo) = await PedirNomeEGrupoAsync("Editar exercício", exercicio.Nome);
        if (nome is null || grupo is null)
            return;

        var erro = await _viewModel.EditarExercicioPessoalAsync(exercicio.Id, nome, grupo);
        if (erro is not null)
            await Shell.Current.MostrarInfoAsync("Não foi possível salvar", erro);
    }

    private async Task ExcluirExercicioAsync(Exercicio exercicio)
    {
        var confirmar = await Shell.Current.MostrarConfirmacaoAsync(
            "Excluir exercício",
            $"Tem certeza que deseja excluir \"{exercicio.Nome}\"? Essa ação não pode ser desfeita.",
            "Excluir",
            "Cancelar");

        if (!confirmar)
            return;

        var erro = await _viewModel.ExcluirExercicioPessoalAsync(exercicio.Id);
        if (erro is not null)
            await Shell.Current.MostrarInfoAsync("Não foi possível excluir", erro);
    }

    private async Task<(string? nome, string? grupo)> PedirNomeEGrupoAsync(string tituloPromptNome, string? nomeInicial)
    {
        var nome = await DisplayPromptAsync(
            tituloPromptNome,
            "Nome do exercício",
            accept: "Continuar",
            cancel: "Cancelar",
            placeholder: "Ex: Rosca martelo na polia",
            maxLength: 60,
            initialValue: nomeInicial ?? string.Empty);

        if (string.IsNullOrWhiteSpace(nome))
            return (null, null);

        var opcoes = _viewModel.GruposMuscularesDisponiveis
            .Append(OpcaoNovoGrupo)
            .ToArray();

        var grupoEscolhido = await DisplayActionSheet(
            "Grupo muscular", "Cancelar", null, opcoes);

        if (string.IsNullOrWhiteSpace(grupoEscolhido) || grupoEscolhido == "Cancelar")
            return (null, null);

        if (grupoEscolhido == OpcaoNovoGrupo)
        {
            grupoEscolhido = await DisplayPromptAsync(
                "Novo grupo muscular",
                "Nome do grupo",
                accept: "Salvar",
                cancel: "Cancelar",
                placeholder: "Ex: Antebraço",
                maxLength: 30);

            if (string.IsNullOrWhiteSpace(grupoEscolhido))
                return (null, null);
        }

        return (nome, grupoEscolhido);
    }
}

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Messaging;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Maui.Messages;

namespace PagnanFitTraining.Maui.ViewModels;

/// <summary>
/// Item "marcador" que representa o cabeçalho de um grupo muscular na lista achatada.
/// Guarda os exercícios do grupo e se está expandido ou não.
/// </summary>
public partial class GrupoHeaderItem : ObservableObject
{
    public string NomeGrupo { get; }
    public List<Exercicio> Exercicios { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Icone))]
    private bool expandido;

    public string Icone => Expandido ? "▾" : "▸";

    public GrupoHeaderItem(string nomeGrupo, List<Exercicio> exercicios, bool expandido = false)
    {
        NomeGrupo = nomeGrupo;
        Exercicios = exercicios;
        this.expandido = expandido;
    }
}

[QueryProperty(nameof(Letra), "Letra")]
public partial class SelecionarExercicioViewModel : ObservableObject
{
    private readonly IExercicioRepository _exercicioRepository;
    private List<Exercicio> _todosExercicios = new();
    private List<GrupoHeaderItem> _grupos = new();

    [ObservableProperty]
    private string letra = string.Empty;

    [ObservableProperty]
    private string filtro = string.Empty;

    /// <summary>
    /// Lista "achatada" com cabeçalhos (GrupoHeaderItem) e exercícios (Exercicio) intercalados.
    /// Os exercícios de um grupo só entram na lista quando o grupo está expandido.
    /// </summary>
    public ObservableCollection<object> Itens { get; } = new();

    [ObservableProperty]
    private bool estaCarregando;

    public SelecionarExercicioViewModel(IExercicioRepository exercicioRepository)
    {
        _exercicioRepository = exercicioRepository;
    }

    public async Task CarregarAsync()
    {
        EstaCarregando = true;
        _todosExercicios = await _exercicioRepository.ListarTodosAsync();
        AplicarFiltro();
        EstaCarregando = false;
    }

    partial void OnFiltroChanged(string value) => AplicarFiltro();

    private void AplicarFiltro()
    {
        var termo = Filtro?.Trim() ?? string.Empty;

        var filtrados = termo.Length == 0
            ? _todosExercicios
            : _todosExercicios
                .Where(e => e.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase)
                         || e.GrupoMuscular.Contains(termo, StringComparison.OrdinalIgnoreCase))
                .ToList();

        // Mantém o estado (aberto/fechado) dos grupos que já existiam, para não fechar
        // tudo de novo a cada letra digitada na busca.
        _grupos = filtrados
            .GroupBy(e => e.GrupoMuscular)
            .OrderBy(g => g.Key)
            .Select(g =>
            {
                var jaExistente = _grupos.FirstOrDefault(gr => gr.NomeGrupo == g.Key);
                var expandidoAnterior = jaExistente?.Expandido ?? false;
                return new GrupoHeaderItem(g.Key, g.OrderBy(e => e.Nome).ToList(), expandidoAnterior);
            })
            .ToList();

        AtualizarItensExibidos();
    }

    private void AtualizarItensExibidos()
    {
        Itens.Clear();
        foreach (var grupo in _grupos)
        {
            Itens.Add(grupo);
            if (grupo.Expandido)
            {
                foreach (var exercicio in grupo.Exercicios)
                    Itens.Add(exercicio);
            }
        }
    }

    public void AlternarGrupo(GrupoHeaderItem grupo)
    {
        grupo.Expandido = !grupo.Expandido;
        AtualizarItensExibidos();
    }

    public async Task SelecionarAsync(Exercicio exercicio)
    {
        WeakReferenceMessenger.Default.Send(new ExercicioSelecionadoMessage(Letra, exercicio));
        await Shell.Current.GoToAsync("..");
    }
}

using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Maui.Messages;

namespace PagnanFitTraining.Maui.ViewModels;

public class SectionHeaderItem
{
    public string Titulo { get; }
    public int Quantidade { get; }

    public SectionHeaderItem(string titulo, int quantidade)
    {
        Titulo = titulo;
        Quantidade = quantidade;
    }
}

public partial class ChipFiltro : ObservableObject
{
    public string Texto { get; }
    public string Valor { get; }

    [ObservableProperty]
    private bool ehSelecionado;

    public ChipFiltro(string texto, string valor, bool selecionado = false)
    {
        Texto = texto;
        Valor = valor;
        ehSelecionado = selecionado;
    }
}

[QueryProperty(nameof(Letra), "Letra")]
public partial class SelecionarExercicioViewModel : ObservableObject
{
    private const string ValorTodos = "\u0001todos";
    private const string ValorPessoais = "\u0001pessoais";

    private readonly IExercicioRepository _exercicioRepository;
    private readonly ISessaoUsuarioService _sessaoUsuarioService;

    private List<Exercicio> _todosExercicios = new();
    private string _grupoSelecionado = ValorTodos;

    [ObservableProperty]
    private string letra = string.Empty;

    [ObservableProperty]
    private string filtro = string.Empty;

    [ObservableProperty]
    private bool estaCarregando;

    public ObservableCollection<ChipFiltro> Chips { get; } = new();

    public ObservableCollection<object> Itens { get; } = new();

    public List<string> GruposMuscularesDisponiveis =>
        _todosExercicios
            .Select(e => e.GrupoMuscular)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .OrderBy(g => g)
            .ToList();

    public SelecionarExercicioViewModel(
        IExercicioRepository exercicioRepository,
        ISessaoUsuarioService sessaoUsuarioService)
    {
        _exercicioRepository = exercicioRepository;
        _sessaoUsuarioService = sessaoUsuarioService;
    }

    public async Task CarregarAsync()
    {
        EstaCarregando = true;

        var usuarioId = _sessaoUsuarioService.UsuarioAtualId;

        _todosExercicios = usuarioId is null
            ? await _exercicioRepository.ListarTodosAsync()
            : await _exercicioRepository.ListarParaUsuarioAsync(usuarioId.Value);

        MontarChips();
        AplicarFiltro();

        EstaCarregando = false;
    }

    private void MontarChips()
    {
        var selecionadoAtual = _grupoSelecionado;

        Chips.Clear();
        Chips.Add(new ChipFiltro("Todos", ValorTodos, selecionadoAtual == ValorTodos));

        foreach (var grupo in GruposMuscularesDisponiveis)
            Chips.Add(new ChipFiltro(grupo, grupo,
                string.Equals(selecionadoAtual, grupo, StringComparison.OrdinalIgnoreCase)));

        if (_todosExercicios.Any(e => e.EhPersonalizado))
            Chips.Add(new ChipFiltro("Pessoais", ValorPessoais, selecionadoAtual == ValorPessoais));

        if (!Chips.Any(c => c.EhSelecionado))
        {
            _grupoSelecionado = ValorTodos;
            Chips[0].EhSelecionado = true;
        }
    }

    partial void OnFiltroChanged(string value) => AplicarFiltro();

    [RelayCommand]
    private void SelecionarChip(ChipFiltro? chip)
    {
        if (chip is null)
            return;

        foreach (var c in Chips)
            c.EhSelecionado = false;

        chip.EhSelecionado = true;
        _grupoSelecionado = chip.Valor;

        AplicarFiltro();
    }

    private void AplicarFiltro()
    {
        IEnumerable<Exercicio> baseList = _todosExercicios;

        if (_grupoSelecionado == ValorPessoais)
            baseList = baseList.Where(e => e.EhPersonalizado);
        else if (_grupoSelecionado != ValorTodos)
            baseList = baseList.Where(e =>
                string.Equals(e.GrupoMuscular, _grupoSelecionado, StringComparison.OrdinalIgnoreCase));

        var termo = Filtro?.Trim() ?? string.Empty;
        if (termo.Length > 0)
            baseList = baseList.Where(e =>
                e.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase) ||
                e.GrupoMuscular.Contains(termo, StringComparison.OrdinalIgnoreCase));

        Itens.Clear();

        foreach (var grupo in baseList.GroupBy(e => e.GrupoMuscular).OrderBy(g => g.Key))
        {
            var exercicios = grupo.OrderBy(e => e.Nome).ToList();
            Itens.Add(new SectionHeaderItem(grupo.Key, exercicios.Count));

            foreach (var exercicio in exercicios)
                Itens.Add(exercicio);
        }
    }

    public async Task<string?> CriarExercicioPessoalAsync(string? nome, string? grupoMuscular)
    {
        nome = (nome ?? string.Empty).Trim();
        grupoMuscular = (grupoMuscular ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(nome))
            return "Digite o nome do exercício.";

        if (string.IsNullOrWhiteSpace(grupoMuscular))
            return "Escolha ou digite o grupo muscular.";

        var usuarioId = _sessaoUsuarioService.UsuarioAtualId;
        if (usuarioId is null)
            return "Nenhum perfil ativo no momento.";

        if (_todosExercicios.Any(e => string.Equals(e.Nome, nome, StringComparison.OrdinalIgnoreCase)))
            return "Já existe um exercício com esse nome.";

        await _exercicioRepository.CriarPersonalizadoAsync(nome, grupoMuscular, usuarioId.Value);

        _grupoSelecionado = grupoMuscular;
        await CarregarAsync();

        return null; 
    }

    public async Task<string?> EditarExercicioPessoalAsync(int exercicioId, string? nome, string? grupoMuscular)
    {
        nome = (nome ?? string.Empty).Trim();
        grupoMuscular = (grupoMuscular ?? string.Empty).Trim();

        if (string.IsNullOrWhiteSpace(nome))
            return "Digite o nome do exercício.";

        if (string.IsNullOrWhiteSpace(grupoMuscular))
            return "Escolha ou digite o grupo muscular.";

        var usuarioId = _sessaoUsuarioService.UsuarioAtualId;
        if (usuarioId is null)
            return "Nenhum perfil ativo no momento.";

        if (_todosExercicios.Any(e => e.Id != exercicioId
                                       && string.Equals(e.Nome, nome, StringComparison.OrdinalIgnoreCase)))
            return "Já existe um exercício com esse nome.";

        var atualizado = await _exercicioRepository.AtualizarPersonalizadoAsync(
            exercicioId, nome, grupoMuscular, usuarioId.Value);

        if (atualizado is null)
            return "Exercício não encontrado ou não pertence a este perfil.";

        _grupoSelecionado = grupoMuscular;
        await CarregarAsync();

        return null;
    }

    public async Task<string?> ExcluirExercicioPessoalAsync(int exercicioId)
    {
        var usuarioId = _sessaoUsuarioService.UsuarioAtualId;
        if (usuarioId is null)
            return "Nenhum perfil ativo no momento.";

        if (await _exercicioRepository.EstaEmUsoAsync(exercicioId))
            return "Este exercício está em uso em um ou mais treinos e não pode ser excluído. Remova-o dos treinos antes.";

        var ok = await _exercicioRepository.ExcluirPersonalizadoAsync(exercicioId, usuarioId.Value);
        if (!ok)
            return "Não foi possível excluir. O exercício pode não existir ou não pertencer a este perfil.";

        await CarregarAsync();
        return null;
    }

    public async Task SelecionarAsync(Exercicio exercicio)
    {
        WeakReferenceMessenger.Default.Send(new ExercicioSelecionadoMessage(Letra, exercicio));
        await Shell.Current.GoToAsync("..");
    }
}

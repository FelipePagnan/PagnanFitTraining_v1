using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

public class ModeloCardItem
{
    public ModeloTreino Modelo { get; }
    public string Nome => Modelo.Nome;
    public string Split { get; }
    public string Subtitulo { get; }

    public ModeloCardItem(ModeloTreino modelo)
    {
        Modelo = modelo;
        Split = ConstruirSplit(modelo.FrequenciaSemanal, modelo.Dias.Count);
        Subtitulo = ConstruirSubtitulo(modelo);
    }

    private static string ConstruirSplit(int frequencia, int totalDias)
    {
        var n = totalDias > 0 ? totalDias : frequencia;
        n = Math.Clamp(n, 1, 6);

        var letras = new char[n];
        for (var i = 0; i < n; i++)
            letras[i] = (char)('A' + i);

        return new string(letras);
    }

    private static string ConstruirSubtitulo(ModeloTreino modelo)
    {
        var freq = $"{modelo.FrequenciaSemanal}x por semana";

        var objetivo = modelo.Objetivo switch
        {
            ObjetivoTreino.Hipertrofia => "Hipertrofia",
            ObjetivoTreino.Forca => "Força",
            ObjetivoTreino.ResistenciaMuscular => "Resistência muscular",
            ObjetivoTreino.Emagrecimento => "Emagrecimento",
            _ => null
        };

        return objetivo is null ? freq : $"{objetivo} · {freq}";
    }
}

[QueryProperty(nameof(Categoria), "Categoria")]
[QueryProperty(nameof(Nivel), "Nivel")]
[QueryProperty(nameof(Objetivo), "Objetivo")]
public partial class EscolherModeloViewModel : ObservableObject
{
    private const string ValorTodos = "\u0001todos";

    private readonly IModeloTreinoRepository _modeloTreinoRepository;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Trilha))]
    private string categoria = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Trilha))]
    private string nivel = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Trilha))]
    private string objetivo = string.Empty;

    public string Trilha => string.IsNullOrEmpty(Nivel)
        ? $"{RotulosHelper.Categoria(Categoria)}  ›  Todos os treinos"
        : string.IsNullOrEmpty(Objetivo)
            ? $"{RotulosHelper.Categoria(Categoria)}  ›  {RotulosHelper.Nivel(Nivel)}"
            : $"{RotulosHelper.Categoria(Categoria)}  ›  {RotulosHelper.Nivel(Nivel)}  ›  {RotulosHelper.Objetivo(Objetivo)}";

    private List<ModeloTreino> _todosModelos = new();
    private string _nivelSelecionado = ValorTodos;
    private bool _agruparPorNivel;

    public ObservableCollection<ChipFiltro> Chips { get; } = new();

    public ObservableCollection<object> Itens { get; } = new();

    [ObservableProperty]
    private bool exibirChips;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoEstaCarregando))]
    private bool estaCarregando;

    public bool NaoEstaCarregando => !EstaCarregando;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemModelos))]
    private bool listaVazia;

    public bool TemModelos => !ListaVazia;

    public EscolherModeloViewModel(IModeloTreinoRepository modeloTreinoRepository)
    {
        _modeloTreinoRepository = modeloTreinoRepository;
    }

    public async Task CarregarAsync()
    {
        EstaCarregando = true;

        var categoriaEnum = Enum.Parse<CategoriaTreino>(Categoria);
        _agruparPorNivel = string.IsNullOrEmpty(Nivel);

        if (_agruparPorNivel)
        {
            _todosModelos = await _modeloTreinoRepository.ListarPorCategoriaAsync(categoriaEnum);
        }
        else
        {
            var nivelEnum = Enum.Parse<NivelTreino>(Nivel);
            ObjetivoTreino? objetivoEnum = string.IsNullOrEmpty(Objetivo)
                ? null
                : Enum.Parse<ObjetivoTreino>(Objetivo);

            _todosModelos = await _modeloTreinoRepository.ListarPorFiltroAsync(categoriaEnum, nivelEnum, objetivoEnum);
        }

        ExibirChips = _agruparPorNivel;
        if (_agruparPorNivel)
            MontarChips();

        AplicarFiltro();

        ListaVazia = _todosModelos.Count == 0;
        EstaCarregando = false;
    }

    private void MontarChips()
    {
        var selecionadoAtual = _nivelSelecionado;

        Chips.Clear();
        Chips.Add(new ChipFiltro("Todos", ValorTodos, selecionadoAtual == ValorTodos));

        foreach (var nivel in _todosModelos.Select(m => m.Nivel).Distinct().OrderBy(n => (int)n))
        {
            var valor = nivel.ToString();
            Chips.Add(new ChipFiltro(NivelLimpo(nivel), valor, selecionadoAtual == valor));
        }

        if (!Chips.Any(c => c.EhSelecionado))
        {
            _nivelSelecionado = ValorTodos;
            Chips[0].EhSelecionado = true;
        }
    }

    [RelayCommand]
    private void SelecionarNivel(ChipFiltro? chip)
    {
        if (chip is null)
            return;

        foreach (var c in Chips)
            c.EhSelecionado = false;

        chip.EhSelecionado = true;
        _nivelSelecionado = chip.Valor;

        AplicarFiltro();
    }

    private void AplicarFiltro()
    {
        Itens.Clear();

        if (!_agruparPorNivel)
        {
            foreach (var modelo in _todosModelos.OrderBy(m => m.FrequenciaSemanal))
                Itens.Add(new ModeloCardItem(modelo));

            return;
        }

        IEnumerable<ModeloTreino> baseList = _todosModelos;
        if (_nivelSelecionado != ValorTodos)
            baseList = baseList.Where(m => m.Nivel.ToString() == _nivelSelecionado);

        foreach (var grupo in baseList.GroupBy(m => m.Nivel).OrderBy(g => (int)g.Key))
        {
            var modelos = grupo.OrderBy(m => m.FrequenciaSemanal).ToList();
            Itens.Add(new SectionHeaderItem(NivelLimpo(grupo.Key), modelos.Count));

            foreach (var modelo in modelos)
                Itens.Add(new ModeloCardItem(modelo));
        }
    }

    private static string NivelLimpo(NivelTreino nivel) => nivel switch
    {
        NivelTreino.Iniciante => "Iniciante",
        NivelTreino.Intermediario => "Intermediário",
        NivelTreino.Avancado => "Avançado",
        _ => nivel.ToString()
    };

    public async Task SelecionarModeloAsync(ModeloTreino modelo)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(Views.ModeloTreinoDetalhePage)}?ModeloId={modelo.Id}");
    }
}

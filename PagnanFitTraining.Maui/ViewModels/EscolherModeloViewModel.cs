using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

[QueryProperty(nameof(Categoria), "Categoria")]
[QueryProperty(nameof(Nivel), "Nivel")]
[QueryProperty(nameof(Objetivo), "Objetivo")]
public partial class EscolherModeloViewModel : ObservableObject
{
    private readonly IModeloTreinoRepository _modeloTreinoRepository;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Trilha))]
    private string categoria = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Trilha))]
    private string nivel = string.Empty;

    // Vem vazio quando a categoria não se divide por objetivo (ex: Treinos Especiais).
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Trilha))]
    private string objetivo = string.Empty;

    public string Trilha => string.IsNullOrEmpty(Nivel)
        ? $"{RotulosHelper.Categoria(Categoria)}  ›  Todos os treinos"
        : string.IsNullOrEmpty(Objetivo)
            ? $"{RotulosHelper.Categoria(Categoria)}  ›  {RotulosHelper.Nivel(Nivel)}"
            : $"{RotulosHelper.Categoria(Categoria)}  ›  {RotulosHelper.Nivel(Nivel)}  ›  {RotulosHelper.Objetivo(Objetivo)}";

    private List<NivelHeaderItem> _grupos = new();

    /// <summary>
    /// Lista "achatada" exibida na tela. No modo filtrado normal, só tem
    /// ModeloTreino. No modo "Todos os treinos disponíveis" (Nivel vazio),
    /// vem com cabeçalhos de nível (NivelHeaderItem) intercalados — só entram
    /// na lista os modelos dos grupos que estiverem expandidos.
    /// </summary>
    public ObservableCollection<object> Itens { get; } = new();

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
        var agruparPorNivel = string.IsNullOrEmpty(Nivel);

        List<ModeloTreino> modelos;

        if (agruparPorNivel)
        {
            // Veio do atalho "Todos os treinos disponíveis": sem filtro de nível/objetivo.
            modelos = await _modeloTreinoRepository.ListarPorCategoriaAsync(categoriaEnum);
        }
        else
        {
            var nivelEnum = Enum.Parse<NivelTreino>(Nivel);
            ObjetivoTreino? objetivoEnum = string.IsNullOrEmpty(Objetivo)
                ? null
                : Enum.Parse<ObjetivoTreino>(Objetivo);

            modelos = await _modeloTreinoRepository.ListarPorFiltroAsync(categoriaEnum, nivelEnum, objetivoEnum);
        }

        if (agruparPorNivel)
        {
            // Agrupa em 3 seções fixas — Iniciante, Intermediário, Avançado — nessa ordem.
            // Começam todas expandidas (mostrando tudo), mas o usuário pode recolher.
            _grupos = modelos
                .GroupBy(m => m.Nivel)
                .OrderBy(g => (int)g.Key)
                .Select(g => new NivelHeaderItem(
                    RotulosHelper.Nivel(g.Key.ToString()),
                    g.OrderBy(m => m.FrequenciaSemanal).ToList()))
                .ToList();
        }
        else
        {
            _grupos = new List<NivelHeaderItem>();
        }

        AtualizarItensExibidos(modelos, agruparPorNivel);

        ListaVazia = modelos.Count == 0;
        EstaCarregando = false;
    }

    private void AtualizarItensExibidos(List<ModeloTreino> modelosSemAgrupar, bool agruparPorNivel)
    {
        Itens.Clear();

        if (!agruparPorNivel)
        {
            foreach (var modelo in modelosSemAgrupar)
                Itens.Add(modelo);
            return;
        }

        foreach (var grupo in _grupos)
        {
            Itens.Add(grupo);

            if (grupo.Expandido)
            {
                foreach (var modelo in grupo.Modelos)
                    Itens.Add(modelo);
            }
        }
    }

    /// <summary>Expande ou recolhe um grupo de nível, atualizando a lista exibida.</summary>
    public void AlternarGrupo(NivelHeaderItem grupo)
    {
        grupo.Expandido = !grupo.Expandido;

        // Reconstrói a lista achatada preservando o estado atual de cada grupo.
        var todosOsModelos = _grupos.SelectMany(g => g.Modelos).ToList();
        AtualizarItensExibidos(todosOsModelos, agruparPorNivel: true);
    }

    public async Task SelecionarModeloAsync(ModeloTreino modelo)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(Views.ModeloTreinoDetalhePage)}?ModeloId={modelo.Id}");
    }
}


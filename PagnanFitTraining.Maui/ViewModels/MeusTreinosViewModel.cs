using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

public partial class MeusTreinosViewModel : ObservableObject
{
    private readonly ITreinoRepository _treinoRepository;
    private readonly ISessaoUsuarioService _sessaoUsuarioService;

    private List<Treino> _todosTreinos = new();

    /// <summary>Lista já filtrada pela busca — é o que a tela mostra de fato.</summary>
    public ObservableCollection<Treino> Treinos { get; } = new();

    [ObservableProperty]
    private string filtro = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoEstaCarregando))]
    private bool estaCarregando;

    public bool NaoEstaCarregando => !EstaCarregando;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemTreinos))]
    private bool listaVazia;

    public bool TemTreinos => !ListaVazia;

    [ObservableProperty]
    private bool buscaSemResultado;

    public MeusTreinosViewModel(ITreinoRepository treinoRepository, ISessaoUsuarioService sessaoUsuarioService)
    {
        _treinoRepository = treinoRepository;
        _sessaoUsuarioService = sessaoUsuarioService;
    }

    public async Task CarregarAsync()
    {
        EstaCarregando = true;

        var usuario = await _sessaoUsuarioService.ObterUsuarioAtualAsync();

        _todosTreinos = usuario is null
            ? new List<Treino>()
            : await _treinoRepository.ListarPorUsuarioAsync(usuario.Id);

        AplicarFiltro();

        EstaCarregando = false;
    }

    partial void OnFiltroChanged(string value) => AplicarFiltro();

    private void AplicarFiltro()
    {
        var termo = Filtro?.Trim() ?? string.Empty;

        var filtrados = termo.Length == 0
            ? _todosTreinos
            : _todosTreinos.Where(t => t.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase)).ToList();

        Treinos.Clear();
        foreach (var treino in filtrados)
            Treinos.Add(treino);

        ListaVazia = _todosTreinos.Count == 0;
        BuscaSemResultado = !ListaVazia && filtrados.Count == 0;
    }

    [RelayCommand]
    private async Task SelecionarTreinoAsync(Treino treino)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(Views.MeuTreinoDetalhePage)}?TreinoId={treino.Id}");
    }

    /// <summary>Alterna o favorito e recarrega a lista (recoloca favoritos no topo).</summary>
    public async Task AlternarFavoritoAsync(Treino treino)
    {
        await _treinoRepository.AlternarFavoritoAsync(treino.Id);
        await CarregarAsync();
    }
}

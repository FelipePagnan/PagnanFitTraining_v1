using System.Collections.ObjectModel;
using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Core.Services;
using PagnanFitTraining.Maui.Popups;
using PagnanFitTraining.Maui.Services;

namespace PagnanFitTraining.Maui.ViewModels;

public partial class MeusTreinosViewModel : ObservableObject
{
    private readonly ITreinoRepository _treinoRepository;
    private readonly ISessaoUsuarioService _sessaoUsuarioService;

    private List<Treino> _todosTreinos = new();

    public ObservableCollection<Treino> Treinos { get; } = new();

    [ObservableProperty]
    private string filtro = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoEstaCarregando))]
    private bool estaCarregando;

    public bool NaoEstaCarregando => !EstaCarregando;

    [ObservableProperty]
    private bool estaProcessando;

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

    public async Task AlternarFavoritoAsync(Treino treino)
    {
        await _treinoRepository.AlternarFavoritoAsync(treino.Id);
        await CarregarAsync();
    }

    public async Task EditarAsync(Treino treino)
    {
        await Shell.Current.GoToAsync($"{nameof(Views.CriarTreinoPage)}?TreinoId={treino.Id}");
    }

    public async Task VerHistoricoAsync(Treino treino)
    {
        await Shell.Current.GoToAsync($"{nameof(Views.HistoricoTreinoPage)}?TreinoId={treino.Id}");
    }

    public async Task DuplicarAsync(Treino treino)
    {
        var completo = await _treinoRepository.ObterPorIdComDetalhesAsync(treino.Id);
        if (completo is null)
            return;

        EstaProcessando = true;

        var copia = TreinoFactory.Duplicar(completo);
        await _treinoRepository.SalvarAsync(copia);

        EstaProcessando = false;

        await Shell.Current.MostrarInfoAsync(
            "Treino duplicado!",
            $"\"{copia.Nome}\" foi adicionado aos seus treinos.");

        await CarregarAsync();
    }

    public async Task ExportarAsync(Treino treino)
    {
        var completo = await _treinoRepository.ObterPorIdComDetalhesAsync(treino.Id);
        if (completo is null)
            return;

        EstaProcessando = true;
        try
        {
            var nomeArquivo = string.Join("_", completo.Nome.Split(Path.GetInvalidFileNameChars())) + ".pdf";
            var bytesPdf = TreinoPdfService.GerarPdfBytes(completo);

            using var stream = new MemoryStream(bytesPdf);
            var resultado = await FileSaver.Default.SaveAsync(nomeArquivo, stream, CancellationToken.None);

            if (resultado.IsSuccessful)
                await Shell.Current.MostrarInfoAsync("PDF salvo!", $"O arquivo foi salvo em:\n{resultado.FilePath}");
            else if (resultado.Exception is not null)
                await Shell.Current.MostrarInfoAsync("Erro ao exportar", resultado.Exception.Message);
        }
        catch (Exception ex)
        {
            await Shell.Current.MostrarInfoAsync("Erro ao exportar", ex.Message);
        }
        finally
        {
            EstaProcessando = false;
        }
    }

    public async Task ExcluirAsync(Treino treino)
    {
        var confirmar = await Shell.Current.MostrarConfirmacaoAsync(
            "Excluir treino",
            $"Tem certeza que quer excluir \"{treino.Nome}\"? Essa ação não pode ser desfeita.",
            "Excluir",
            "Cancelar");

        if (!confirmar)
            return;

        EstaProcessando = true;
        await _treinoRepository.ExcluirAsync(treino.Id);
        EstaProcessando = false;

        await CarregarAsync();
    }
}

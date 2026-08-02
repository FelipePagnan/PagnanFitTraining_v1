using CommunityToolkit.Maui.Storage;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Core.Services;
using PagnanFitTraining.Maui.Popups;
using PagnanFitTraining.Maui.Services;

namespace PagnanFitTraining.Maui.ViewModels;

[QueryProperty(nameof(TreinoId), "TreinoId")]
public partial class MeuTreinoDetalheViewModel : ObservableObject
{
    private readonly ITreinoRepository _treinoRepository;

    [ObservableProperty]
    private int treinoId;

    [ObservableProperty]
    private Treino? treino;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoEstaCarregando))]
    private bool estaCarregando;

    public bool NaoEstaCarregando => !EstaCarregando;

    [ObservableProperty]
    private bool estaExcluindo;

    [ObservableProperty]
    private bool estaDuplicando;

    [ObservableProperty]
    private bool estaExportando;

    public MeuTreinoDetalheViewModel(ITreinoRepository treinoRepository)
    {
        _treinoRepository = treinoRepository;
    }

    public async Task CarregarAsync()
    {
        if (TreinoId == 0)
            return;

        EstaCarregando = true;
        Treino = await _treinoRepository.ObterPorIdComDetalhesAsync(TreinoId);
        EstaCarregando = false;
    }

    [RelayCommand]
    private async Task AlternarFavoritoAsync()
    {
        if (Treino is null)
            return;

        await _treinoRepository.AlternarFavoritoAsync(Treino.Id);
        await CarregarAsync(); // recarrega para refletir o novo estado de favorito
    }

    [RelayCommand]
    private async Task EditarTreinoAsync()
    {
        if (Treino is null)
            return;

        await Shell.Current.GoToAsync($"{nameof(Views.CriarTreinoPage)}?TreinoId={Treino.Id}");
    }

    [RelayCommand]
    private async Task VerHistoricoAsync()
    {
        if (Treino is null)
            return;

        await Shell.Current.GoToAsync($"{nameof(Views.HistoricoTreinoPage)}?TreinoId={Treino.Id}");
    }

    [RelayCommand]
    private async Task DuplicarTreinoAsync()
    {
        if (Treino is null)
            return;

        EstaDuplicando = true;

        var copia = TreinoFactory.Duplicar(Treino);
        await _treinoRepository.SalvarAsync(copia);

        EstaDuplicando = false;

        await Shell.Current.MostrarInfoAsync(
            "Treino duplicado!",
            $"\"{copia.Nome}\" foi adicionado aos seus treinos.");

        await Shell.Current.GoToAsync("..");
    }

    [RelayCommand]
    private async Task ExportarTreinoAsync()
    {
        if (Treino is null)
            return;

        EstaExportando = true;
        try
        {
            var nomeArquivo = string.Join("_", Treino.Nome.Split(Path.GetInvalidFileNameChars())) + ".pdf";
            var bytesPdf = TreinoPdfService.GerarPdfBytes(Treino);

            using var stream = new MemoryStream(bytesPdf);
            var resultado = await FileSaver.Default.SaveAsync(nomeArquivo, stream, CancellationToken.None);

            if (resultado.IsSuccessful)
            {
                await Shell.Current.MostrarInfoAsync("PDF salvo!", $"O arquivo foi salvo em:\n{resultado.FilePath}");
            }
            else if (resultado.Exception is not null)
            {
                await Shell.Current.MostrarInfoAsync("Erro ao exportar", resultado.Exception.Message);
            }
            // Se o usuário cancelou a caixa de salvar, não faz nada (nem erro, nem mensagem de sucesso).
        }
        catch (Exception ex)
        {
            await Shell.Current.MostrarInfoAsync("Erro ao exportar", ex.Message);
        }
        finally
        {
            EstaExportando = false;
        }
    }

    [RelayCommand]
    private async Task ExcluirTreinoAsync()
    {
        if (Treino is null)
            return;

        var confirmar = await Shell.Current.MostrarConfirmacaoAsync(
            "Excluir treino",
            $"Tem certeza que quer excluir \"{Treino.Nome}\"? Essa ação não pode ser desfeita.",
            "Excluir",
            "Cancelar");

        if (!confirmar)
            return;

        EstaExcluindo = true;
        await _treinoRepository.ExcluirAsync(Treino.Id);
        EstaExcluindo = false;

        await Shell.Current.GoToAsync("..");
    }
}

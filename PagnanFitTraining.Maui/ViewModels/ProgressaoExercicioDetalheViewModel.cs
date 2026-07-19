using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

/// <summary>Uma linha do histórico de progressão, já formatada pra exibição.</summary>
public class ItemProgressaoViewModel
{
    public string DataTexto { get; }
    public string CargaRepsTexto { get; }

    /// <summary>Se esse ponto foi um recorde pessoal na época em que foi registrado.</summary>
    public bool EhRecorde { get; }

    public ItemProgressaoViewModel(PontoProgressao ponto, bool ehRecorde)
    {
        DataTexto = ponto.Data.ToLocalTime().ToString("dd/MM/yyyy");
        var cargaTexto = ponto.Carga?.ToString("0.##") ?? "—";
        var repsTexto = ponto.Repeticoes?.ToString() ?? "—";
        CargaRepsTexto = $"{cargaTexto} kg x {repsTexto}";
        EhRecorde = ehRecorde;
    }
}

[QueryProperty(nameof(ExercicioId), "ExercicioId")]
[QueryProperty(nameof(NomeExercicio), "NomeExercicio")]
public partial class ProgressaoExercicioDetalheViewModel : ObservableObject
{
    private readonly ISessaoTreinoRepository _sessaoRepository;
    private readonly ISessaoUsuarioService _sessaoUsuarioService;

    [ObservableProperty]
    private int exercicioId;

    [ObservableProperty]
    private string nomeExercicio = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoEstaCarregando))]
    private bool estaCarregando;

    public bool NaoEstaCarregando => !EstaCarregando;

    [ObservableProperty]
    private string resumoEvolucao = string.Empty;

    [ObservableProperty]
    private bool temResumo;

    [ObservableProperty]
    private string recordeAtualTexto = string.Empty;

    [ObservableProperty]
    private bool temRecorde;

    public ObservableCollection<ItemProgressaoViewModel> Itens { get; } = new();

    public ProgressaoExercicioDetalheViewModel(ISessaoTreinoRepository sessaoRepository, ISessaoUsuarioService sessaoUsuarioService)
    {
        _sessaoRepository = sessaoRepository;
        _sessaoUsuarioService = sessaoUsuarioService;
    }

    public async Task CarregarAsync()
    {
        EstaCarregando = true;

        var usuario = await _sessaoUsuarioService.ObterUsuarioAtualAsync();

        Itens.Clear();
        TemResumo = false;
        TemRecorde = false;

        if (usuario is not null)
        {
            // Vem escapado da rota (query string) — desfaz antes de usar.
            NomeExercicio = Uri.UnescapeDataString(NomeExercicio ?? string.Empty);

            var pontos = await _sessaoRepository.ObterProgressaoAsync(usuario.Id, ExercicioId);

            // Marca cada ponto como recorde ou não, acompanhando o máximo acumulado
            // até aquele momento — mostra a evolução dos recordes ao longo do tempo.
            decimal? recordeAcumulado = null;
            foreach (var ponto in pontos)
            {
                var ehRecorde = ponto.Carga.HasValue && (recordeAcumulado is null || ponto.Carga.Value > recordeAcumulado.Value);
                if (ehRecorde)
                    recordeAcumulado = ponto.Carga;

                Itens.Add(new ItemProgressaoViewModel(ponto, ehRecorde));
            }

            if (recordeAcumulado.HasValue)
            {
                RecordeAtualTexto = $"🏆 Recorde atual: {recordeAcumulado:0.##} kg";
                TemRecorde = true;
            }

            var comCarga = pontos.Where(p => p.Carga.HasValue).ToList();
            if (comCarga.Count >= 2)
            {
                var primeira = comCarga.First().Carga!.Value;
                var ultima = comCarga.Last().Carga!.Value;
                var diferenca = ultima - primeira;
                var sinal = diferenca > 0 ? "+" : "";

                ResumoEvolucao = $"Primeira vez: {primeira:0.##} kg  →  Mais recente: {ultima:0.##} kg  ({sinal}{diferenca:0.##} kg)";
                TemResumo = true;
            }
        }

        EstaCarregando = false;
    }
}

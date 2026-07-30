using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

public class ItemProgressaoViewModel
{
    public string DataTexto { get; }
    public string CargaRepsTexto { get; }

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
    private bool temResumo;

    [ObservableProperty]
    private string evolucaoTexto = string.Empty;

    [ObservableProperty]
    private bool temRecorde;

    [ObservableProperty]
    private string recordeValorTexto = string.Empty;

    [ObservableProperty]
    private bool temGrafico;

    public List<(double Valor, bool EhRecorde)> PontosGrafico { get; } = new();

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
        PontosGrafico.Clear();
        TemResumo = false;
        TemRecorde = false;
        TemGrafico = false;

        if (usuario is not null)
        {
            NomeExercicio = Uri.UnescapeDataString(NomeExercicio ?? string.Empty);

            var pontos = await _sessaoRepository.ObterProgressaoAsync(usuario.Id, ExercicioId);

            decimal? recordeAcumulado = null;
            foreach (var ponto in pontos)
            {
                var ehRecorde = ponto.Carga.HasValue && (recordeAcumulado is null || ponto.Carga.Value > recordeAcumulado.Value);
                if (ehRecorde)
                    recordeAcumulado = ponto.Carga;

                Itens.Add(new ItemProgressaoViewModel(ponto, ehRecorde));

                if (ponto.Carga.HasValue)
                    PontosGrafico.Add(((double)ponto.Carga.Value, ehRecorde));
            }

            if (recordeAcumulado.HasValue)
            {
                RecordeValorTexto = $"{recordeAcumulado:0.##} kg";
                TemRecorde = true;
            }

            var comCarga = pontos.Where(p => p.Carga.HasValue).ToList();
            if (comCarga.Count >= 2)
            {
                var primeira = comCarga.First().Carga!.Value;
                var ultima = comCarga.Last().Carga!.Value;
                var diferenca = ultima - primeira;
                var sinal = diferenca > 0 ? "+" : "";

                EvolucaoTexto = $"{sinal}{diferenca:0.##} kg";
                TemResumo = true;
            }

            TemGrafico = PontosGrafico.Count >= 2;
        }

        EstaCarregando = false;
    }
}

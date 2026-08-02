using System.Collections.ObjectModel;
using System.Globalization;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Maui.Popups;

namespace PagnanFitTraining.Maui.ViewModels;

public partial class ItemExecucaoViewModel : ObservableObject
{
    public int SessaoExercicioId { get; }
    public int ExercicioId { get; }
    public string NomeExercicio { get; }
    public string AlvoTexto { get; }

    [ObservableProperty]
    private bool concluido;

    [ObservableProperty]
    private string cargaTexto = string.Empty;

    [ObservableProperty]
    private string repeticoesTexto = string.Empty;

    public ItemExecucaoViewModel(SessaoExercicio sessaoExercicio)
    {
        SessaoExercicioId = sessaoExercicio.Id;
        ExercicioId = sessaoExercicio.TreinoExercicio.ExercicioId;
        NomeExercicio = sessaoExercicio.TreinoExercicio.Exercicio.Nome;
        AlvoTexto = $"Alvo: {sessaoExercicio.TreinoExercicio.SeriesRepeticoesTexto}";

        concluido = sessaoExercicio.Concluido;
        cargaTexto = sessaoExercicio.CargaUtilizada?.ToString("0.##", CultureInfo.InvariantCulture) ?? string.Empty;
        repeticoesTexto = sessaoExercicio.RepeticoesRealizadas?.ToString()
            ?? sessaoExercicio.TreinoExercicio.Repeticoes.ToString();
    }

    partial void OnRepeticoesTextoChanged(string value)
    {
        var filtrado = new string(value.Where(char.IsDigit).ToArray());
        if (filtrado != value)
            RepeticoesTexto = filtrado;
    }

    partial void OnCargaTextoChanged(string value)
    {
        var filtrado = FiltrarCarga(value);
        if (filtrado != value)
            CargaTexto = filtrado;
    }

    private static string FiltrarCarga(string valor)
    {
        var sb = new StringBuilder();
        var temSeparador = false;

        foreach (var c in valor)
        {
            if (char.IsDigit(c))
            {
                sb.Append(c);
            }
            else if ((c == '.' || c == ',') && !temSeparador)
            {
                sb.Append('.');
                temSeparador = true;
            }
        }

        return sb.ToString();
    }
}

[QueryProperty(nameof(TreinoDiaId), "TreinoDiaId")]
public partial class ExecutarTreinoViewModel : ObservableObject
{
    private readonly ISessaoTreinoRepository _sessaoRepository;
    private readonly ISessaoUsuarioService _sessaoUsuarioService;

    private CancellationTokenSource? _timerCancelamento;

    [ObservableProperty]
    private int treinoDiaId;

    [ObservableProperty]
    private string tituloDia = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoEstaCarregando))]
    private bool estaCarregando;

    public bool NaoEstaCarregando => !EstaCarregando;

    [ObservableProperty]
    private bool timerAtivo;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TempoFormatado))]
    private int segundosDecorridos;

    public string TempoFormatado => TimeSpan.FromSeconds(Math.Max(SegundosDecorridos, 0)).ToString(@"mm\:ss");

    public ObservableCollection<ItemExecucaoViewModel> Itens { get; } = new();

    public ExecutarTreinoViewModel(ISessaoTreinoRepository sessaoRepository, ISessaoUsuarioService sessaoUsuarioService)
    {
        _sessaoRepository = sessaoRepository;
        _sessaoUsuarioService = sessaoUsuarioService;
    }

    public async Task CarregarAsync()
    {
        EstaCarregando = true;

        var sessao = await _sessaoRepository.IniciarOuRetomarSessaoAsync(TreinoDiaId);
        var sessaoDetalhada = await _sessaoRepository.ObterComDetalhesAsync(sessao.Id);

        Itens.Clear();

        if (sessaoDetalhada is not null)
        {
            TituloDia = sessaoDetalhada.TreinoDia.Titulo;

            foreach (var sessaoExercicio in sessaoDetalhada.Exercicios.OrderBy(e => e.TreinoExercicio.Ordem))
                Itens.Add(new ItemExecucaoViewModel(sessaoExercicio));
        }

        EstaCarregando = false;
    }

    public async Task SalvarItemAsync(ItemExecucaoViewModel item)
    {
        decimal? carga = decimal.TryParse(item.CargaTexto, NumberStyles.Number, CultureInfo.InvariantCulture, out var c) ? c : null;
        int? repeticoes = int.TryParse(item.RepeticoesTexto, out var r) ? r : null;

        // Verifica o recorde ANTES de salvar, pra comparar com o valor novo.
        decimal? recordeAnterior = null;
        if (carga.HasValue)
        {
            var usuario = await _sessaoUsuarioService.ObterUsuarioAtualAsync();
            if (usuario is not null)
                recordeAnterior = await _sessaoRepository.ObterRecordeCargaAsync(usuario.Id, item.ExercicioId);
        }

        await _sessaoRepository.AtualizarExercicioAsync(item.SessaoExercicioId, item.Concluido, carga, repeticoes);

        if (carga.HasValue && recordeAnterior.HasValue && carga.Value > recordeAnterior.Value)
        {
            await Shell.Current.MostrarInfoAsync(
                "Novo recorde!",
                $"Você bateu seu recorde anterior de {recordeAnterior:0.##} kg em {item.NomeExercicio}!\nNovo recorde: {carga:0.##} kg",
                "Show!");
        }
    }

    public void IniciarDescanso()
    {
        _timerCancelamento?.Cancel();
        _timerCancelamento = new CancellationTokenSource();

        SegundosDecorridos = 0;
        TimerAtivo = true;

        _ = ContarAsync(_timerCancelamento.Token);
    }

    private async Task ContarAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(1000, token);
                SegundosDecorridos++;
            }
        }
        catch (TaskCanceledException)
        {
        }
    }

    [RelayCommand]
    private void PararDescanso()
    {
        _timerCancelamento?.Cancel();
        TimerAtivo = false;
    }

    [RelayCommand]
    private async Task FinalizarAsync()
    {
        _timerCancelamento?.Cancel();

        foreach (var item in Itens)
            await SalvarItemAsync(item);

        await Shell.Current.MostrarInfoAsync("Treino registrado!", "Essa sessão foi salva no seu histórico.");
        await Shell.Current.GoToAsync("..");
    }
}

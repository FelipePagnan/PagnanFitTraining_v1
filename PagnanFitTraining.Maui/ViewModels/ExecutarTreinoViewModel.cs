using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Maui.Popups;

namespace PagnanFitTraining.Maui.ViewModels;

/// <summary>Um exercício dentro da execução do treino de hoje.</summary>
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

    /// <summary>Repetições: só dígitos, nada de letras, vírgulas ou outros símbolos.</summary>
    partial void OnRepeticoesTextoChanged(string value)
    {
        var filtrado = new string(value.Where(char.IsDigit).ToArray());
        if (filtrado != value)
            RepeticoesTexto = filtrado;
    }

    /// <summary>
    /// Carga: dígitos e no máximo um separador decimal (aceita "," ou "." digitado,
    /// mas sempre normaliza pra "." — ex: "12,5" e "12.5" viram "12.5").
    /// </summary>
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

    // Usado pra "cancelar" o cronômetro em andamento quando o usuário para o
    // descanso ou marca outro exercício antes de parar o anterior.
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

    /// <summary>Chamado sempre que o usuário marca/desmarca um exercício ou edita carga/reps.</summary>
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

        var linhasAfetadas = await _sessaoRepository.AtualizarExercicioAsync(item.SessaoExercicioId, item.Concluido, carga, repeticoes);

        // Diagnóstico temporário: registra cada tentativa de salvar, pra descobrir
        // por que às vezes o valor não gruda no banco.
        try
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "diagnostico_salvar.txt");
            File.AppendAllText(path,
                $"[{DateTime.Now:HH:mm:ss.fff}] SessaoExercicioId={item.SessaoExercicioId} ExercicioId={item.ExercicioId} " +
                $"Carga={carga} Concluido={item.Concluido} RecordeAnterior={recordeAnterior} LinhasAfetadas={linhasAfetadas}{Environment.NewLine}");
        }
        catch { /* ignora se não conseguir escrever o log */ }

        if (carga.HasValue && recordeAnterior.HasValue && carga.Value > recordeAnterior.Value)
        {
            await Shell.Current.MostrarInfoAsync(
                "🏆 Novo recorde!",
                $"Você bateu seu recorde anterior de {recordeAnterior:0.##} kg em {item.NomeExercicio}!\nNovo recorde: {carga:0.##} kg",
                "Show!");
        }
    }

    /// <summary>
    /// Chamado quando um exercício é marcado como concluído — começa a contar o
    /// descanso do zero. Cada pessoa descansa um tempo diferente, então não tem
    /// alvo fixo: o usuário para quando quiser, com o botão "Parar".
    /// </summary>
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
            // Cancelado por "Parar" — sem problema.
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

        // Garante que tudo foi salvo, mesmo que o usuário tenha digitado um valor
        // e clicado direto em "Finalizar" sem tirar o foco do campo antes (o que
        // faria o salvamento automático via Unfocused nunca disparar).
        foreach (var item in Itens)
            await SalvarItemAsync(item);

        await Shell.Current.MostrarInfoAsync("Treino registrado!", "Essa sessão foi salva no seu histórico.");
        await Shell.Current.GoToAsync("..");
    }
}

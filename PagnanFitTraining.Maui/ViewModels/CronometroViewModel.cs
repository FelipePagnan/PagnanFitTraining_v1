using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace PagnanFitTraining.Maui.ViewModels;

public partial class CronometroViewModel : ObservableObject
{
    private CancellationTokenSource? _cts;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TempoFormatado))]
    [NotifyPropertyChangedFor(nameof(TextoBotaoPrincipal))]
    private int segundosDecorridos;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TextoBotaoPrincipal))]
    private bool estaRodando;

    public string TempoFormatado => TimeSpan.FromSeconds(SegundosDecorridos).ToString(@"hh\:mm\:ss");

    public string TextoBotaoPrincipal => EstaRodando
        ? "Pausar"
        : (SegundosDecorridos == 0 ? "Iniciar" : "Continuar");

    public CronometroViewModel()
    {
        _cts = new CancellationTokenSource();
        _ = ContarAsync(_cts.Token);
    }

    private async Task ContarAsync(CancellationToken token)
    {
        try
        {
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(1000, token);
                if (EstaRodando)
                    SegundosDecorridos++;
            }
        }
        catch (TaskCanceledException)
        {
            // Encerrado junto com a tela — sem problema.
        }
    }

    [RelayCommand]
    private void AlternarExecucao()
    {
        EstaRodando = !EstaRodando;
    }

    [RelayCommand]
    private void Zerar()
    {
        EstaRodando = false;
        SegundosDecorridos = 0;
    }

    /// <summary>Chamado quando a página é fechada, pra parar o laço de contagem em segundo plano.</summary>
    public void PararLoop()
    {
        _cts?.Cancel();
    }
}

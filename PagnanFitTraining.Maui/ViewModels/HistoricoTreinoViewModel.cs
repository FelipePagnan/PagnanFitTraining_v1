using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

/// <summary>Uma linha de histórico já formatada pra exibição.</summary>
public class ItemHistoricoViewModel
{
    public string DataTexto { get; }
    public string DiaTexto { get; }
    public string ProgressoTexto { get; }

    public ItemHistoricoViewModel(SessaoTreino sessao)
    {
        DataTexto = sessao.Data.ToLocalTime().ToString("dd/MM/yyyy 'às' HH:mm");
        DiaTexto = sessao.TreinoDia.Titulo;

        var total = sessao.Exercicios.Count;
        var concluidos = sessao.Exercicios.Count(e => e.Concluido);
        ProgressoTexto = total == 0
            ? "Sem exercícios registrados"
            : $"{concluidos} de {total} exercícios concluídos";
    }
}

[QueryProperty(nameof(TreinoId), "TreinoId")]
public partial class HistoricoTreinoViewModel : ObservableObject
{
    private readonly ISessaoTreinoRepository _sessaoRepository;

    [ObservableProperty]
    private int treinoId;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoEstaCarregando))]
    private bool estaCarregando;

    public bool NaoEstaCarregando => !EstaCarregando;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemHistorico))]
    private bool historicoVazio;

    public bool TemHistorico => !HistoricoVazio;

    public ObservableCollection<ItemHistoricoViewModel> Itens { get; } = new();

    public HistoricoTreinoViewModel(ISessaoTreinoRepository sessaoRepository)
    {
        _sessaoRepository = sessaoRepository;
    }

    public async Task CarregarAsync()
    {
        EstaCarregando = true;

        var sessoes = await _sessaoRepository.ListarHistoricoPorTreinoAsync(TreinoId);

        Itens.Clear();
        foreach (var sessao in sessoes)
            Itens.Add(new ItemHistoricoViewModel(sessao));

        HistoricoVazio = Itens.Count == 0;
        EstaCarregando = false;
    }
}

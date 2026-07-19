using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Core.Services;
using PagnanFitTraining.Maui.Messages;
using PagnanFitTraining.Maui.Popups;

namespace PagnanFitTraining.Maui.ViewModels;

public partial class ExercicioCriacaoItem : ObservableObject
{
    private const int SeriesMinimo = 1;
    private const int SeriesMaximo = 5;
    private const int RepeticoesMinimo = 1;
    private const int RepeticoesMaximo = 20;

    public int ExercicioId { get; }
    public string NomeExercicio { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SeriesRepeticoesTexto))]
    private int series = 3;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SeriesRepeticoesTexto))]
    private int repeticoes = 12;

    public string SeriesRepeticoesTexto => $"{Series}x{Repeticoes}";

    public ExercicioCriacaoItem(Exercicio exercicio)
    {
        ExercicioId = exercicio.Id;
        NomeExercicio = exercicio.Nome;
    }

    public void AumentarSeries()
    {
        if (Series < SeriesMaximo) Series++;
    }

    public void DiminuirSeries()
    {
        if (Series > SeriesMinimo) Series--;
    }

    public void AumentarRepeticoes()
    {
        if (Repeticoes < RepeticoesMaximo) Repeticoes++;
    }

    public void DiminuirRepeticoes()
    {
        if (Repeticoes > RepeticoesMinimo) Repeticoes--;
    }
}

public partial class DiaCriacaoItem : ObservableObject
{
    public string Letra { get; }

    [ObservableProperty]
    private string nomeDia;

    public ObservableCollection<ExercicioCriacaoItem> Exercicios { get; } = new();

    public DiaCriacaoItem(string letra)
    {
        Letra = letra;
        nomeDia = $"Treino {letra}";
    }
}

[QueryProperty(nameof(TreinoId), "TreinoId")]
public partial class CriarTreinoViewModel : ObservableObject, IRecipient<ExercicioSelecionadoMessage>
{
    private readonly ITreinoRepository _treinoRepository;
    private readonly ISessaoUsuarioService _sessaoUsuarioService;

    // Se controlando via query string ("TreinoId=5"), estamos editando um treino existente.
    // Se ninguém passar nada, o valor fica 0 e é modo de criação.
    [ObservableProperty]
    private int treinoId;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TituloPagina))]
    private bool modoEdicao;

    public string TituloPagina => ModoEdicao ? "Editar treino" : "Criar treino";

    [ObservableProperty]
    private string nome = string.Empty;

    [ObservableProperty]
    private int frequenciaSemanal = 3;

    public ObservableCollection<DiaCriacaoItem> Dias { get; } = new();

    [ObservableProperty]
    private bool estaSalvando;

    [ObservableProperty]
    private bool estaCarregando;

    // Evita que a regeneração automática dos dias (disparada ao mudar a frequência)
    // apague os dados enquanto ainda estamos carregando um treino existente para edição.
    private bool _carregandoDados;

    public CriarTreinoViewModel(ITreinoRepository treinoRepository, ISessaoUsuarioService sessaoUsuarioService)
    {
        _treinoRepository = treinoRepository;
        _sessaoUsuarioService = sessaoUsuarioService;

        WeakReferenceMessenger.Default.Register(this);
    }

    partial void OnFrequenciaSemanalChanged(int value)
    {
        if (!_carregandoDados)
            GerarDias();
    }

    /// <summary>Chamado ao abrir a tela em modo de criação (sem TreinoId).</summary>
    public void PrepararNovo()
    {
        if (Dias.Count == 0)
            GerarDias();
    }

    /// <summary>Chamado ao abrir a tela em modo de edição (com TreinoId na rota).</summary>
    public async Task CarregarParaEdicaoAsync()
    {
        EstaCarregando = true;

        var treino = await _treinoRepository.ObterPorIdComDetalhesAsync(TreinoId);

        if (treino is not null)
        {
            ModoEdicao = true;
            Nome = treino.Nome;

            _carregandoDados = true;
            FrequenciaSemanal = treino.FrequenciaSemanal;

            Dias.Clear();
            foreach (var dia in treino.Dias.OrderBy(d => d.Ordem))
            {
                var item = new DiaCriacaoItem(dia.Letra) { NomeDia = dia.FocoMuscular };

                foreach (var ex in dia.Exercicios.OrderBy(e => e.Ordem))
                {
                    item.Exercicios.Add(new ExercicioCriacaoItem(ex.Exercicio)
                    {
                        Series = ex.Series,
                        Repeticoes = ex.Repeticoes
                    });
                }

                Dias.Add(item);
            }

            _carregandoDados = false;
        }

        EstaCarregando = false;
    }

    /// <summary>
    /// Recalcula a lista de dias com base na frequência, mas preserva o nome e os
    /// exercícios já preenchidos nos dias que continuam existindo (mesma letra).
    /// </summary>
    private void GerarDias()
    {
        var letras = TreinoFactory.SugerirLetrasPorFrequencia(FrequenciaSemanal);

        var novosDias = letras
            .Select(letra => Dias.FirstOrDefault(d => d.Letra == letra) ?? new DiaCriacaoItem(letra))
            .ToList();

        Dias.Clear();
        foreach (var dia in novosDias)
            Dias.Add(dia);
    }

    [RelayCommand]
    private async Task AdicionarExercicioAsync(DiaCriacaoItem dia)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(Views.SelecionarExercicioPage)}?Letra={dia.Letra}");
    }

    [RelayCommand]
    private async Task CancelarAsync()
    {
        var confirmar = await Shell.Current.MostrarConfirmacaoAsync(
            "Cancelar edição",
            "Suas alterações não salvas serão perdidas. Deseja cancelar mesmo assim?",
            "Sim, cancelar",
            "Voltar a editar");

        if (!confirmar)
            return;

        await Shell.Current.GoToAsync("..");
    }

    public void Receive(ExercicioSelecionadoMessage message)
    {
        var dia = Dias.FirstOrDefault(d => d.Letra == message.Letra);
        dia?.Exercicios.Add(new ExercicioCriacaoItem(message.Exercicio));
    }

    [RelayCommand]
    private async Task SalvarTreinoAsync()
    {
        if (string.IsNullOrWhiteSpace(Nome))
        {
            await Shell.Current.MostrarInfoAsync("Falta o nome", "Dê um nome para o seu treino.");
            return;
        }

        if (Dias.Any(d => d.Exercicios.Count == 0))
        {
            await Shell.Current.MostrarInfoAsync(
                "Dia sem exercício",
                "Adicione pelo menos um exercício em cada dia antes de salvar.");
            return;
        }

        EstaSalvando = true;

        try
        {
            var novosDias = Dias.Select((dia, i) => new TreinoDia
            {
                Letra = dia.Letra,
                FocoMuscular = string.IsNullOrWhiteSpace(dia.NomeDia) ? $"Treino {dia.Letra}" : dia.NomeDia.Trim(),
                Ordem = i,
                Exercicios = dia.Exercicios.Select((ex, j) => new TreinoExercicio
                {
                    ExercicioId = ex.ExercicioId,
                    Series = ex.Series,
                    Repeticoes = ex.Repeticoes,
                    Ordem = j
                }).ToList()
            }).ToList();

            string mensagemTitulo;
            string mensagemCorpo;

            if (ModoEdicao)
            {
                await _treinoRepository.AtualizarComDiasAsync(TreinoId, Nome.Trim(), FrequenciaSemanal, novosDias);
                mensagemTitulo = "Treino atualizado!";
                mensagemCorpo = $"\"{Nome.Trim()}\" foi atualizado.";
            }
            else
            {
                var usuario = await _sessaoUsuarioService.ObterUsuarioAtualAsync();
                if (usuario is null)
                {
                    EstaSalvando = false;
                    return;
                }

                var treino = new Treino
                {
                    UsuarioId = usuario.Id,
                    Nome = Nome.Trim(),
                    FrequenciaSemanal = FrequenciaSemanal,
                    Dias = novosDias
                };

                await _treinoRepository.SalvarAsync(treino);
                mensagemTitulo = "Treino criado!";
                mensagemCorpo = $"\"{treino.Nome}\" foi salvo nos seus treinos.";
            }

            EstaSalvando = false;

            await Shell.Current.MostrarInfoAsync(mensagemTitulo, mensagemCorpo);
            await Shell.Current.GoToAsync("//MainPage");
        }
        catch (Exception ex)
        {
            EstaSalvando = false;

            // Registra num arquivo próprio (não depende do capturador global,
            // que não estava pegando esse erro) e mostra na tela imediatamente.
            try
            {
                var path = Path.Combine(FileSystem.AppDataDirectory, "erro_salvar_treino.txt");
                File.WriteAllText(path, $"[{DateTime.Now}]{Environment.NewLine}{ex}");
            }
            catch { /* se nem isso funcionar, segue só com o alerta na tela */ }

            await Shell.Current.MostrarInfoAsync(
                "Erro ao salvar",
                $"{ex.GetType().Name}: {ex.Message}");
        }
    }
}

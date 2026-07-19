using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

public partial class CriarTreinoPage : ContentPage
{
    private readonly CriarTreinoViewModel _viewModel;
    private bool _jaCarregou;

    public CriarTreinoPage(CriarTreinoViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;

        Loaded += async (_, _) =>
        {
            // O evento Loaded pode disparar mais de uma vez (por exemplo, ao voltar da
            // tela de escolher exercício). Sem essa proteção, o modo de edição recarregaria
            // o treino do banco de novo, apagando o exercício recém-adicionado em memória.
            if (_jaCarregou)
                return;

            _jaCarregou = true;

            if (_viewModel.TreinoId > 0)
                await _viewModel.CarregarParaEdicaoAsync();
            else
                _viewModel.PrepararNovo();
        };
    }

    private void OnAumentarFrequenciaClicked(object? sender, EventArgs e)
    {
        if (_viewModel.FrequenciaSemanal < 7)
            _viewModel.FrequenciaSemanal++;
    }

    private void OnDiminuirFrequenciaClicked(object? sender, EventArgs e)
    {
        if (_viewModel.FrequenciaSemanal > 1)
            _viewModel.FrequenciaSemanal--;
    }

    private void OnAdicionarExercicioClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: DiaCriacaoItem dia })
            _viewModel.AdicionarExercicioCommand.Execute(dia);
    }

    private void OnRemoverExercicioClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ExercicioCriacaoItem exercicio })
        {
            foreach (var dia in _viewModel.Dias)
            {
                if (dia.Exercicios.Remove(exercicio))
                    break;
            }
        }
    }

    private void OnAumentarSeriesClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ExercicioCriacaoItem exercicio })
            exercicio.AumentarSeries();
    }

    private void OnDiminuirSeriesClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ExercicioCriacaoItem exercicio })
            exercicio.DiminuirSeries();
    }

    private void OnAumentarRepeticoesClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ExercicioCriacaoItem exercicio })
            exercicio.AumentarRepeticoes();
    }

    private void OnDiminuirRepeticoesClicked(object? sender, EventArgs e)
    {
        if (sender is Button { BindingContext: ExercicioCriacaoItem exercicio })
            exercicio.DiminuirRepeticoes();
    }
}

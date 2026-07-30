using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Data.Seed;

public class ModeloTreinoBuilder
{
    private readonly IReadOnlyDictionary<string, int> _idsPorNome;

    public ModeloTreinoBuilder(IReadOnlyDictionary<string, int> idsPorNome)
    {
        _idsPorNome = idsPorNome ?? throw new ArgumentNullException(nameof(idsPorNome));
    }

    private ModeloTreinoExercicio Ex(string nome, int series, int reps, int ordem)
    {
        if (string.IsNullOrWhiteSpace(nome))
            throw new ArgumentException("O nome do exercício não pode ser vazio.", nameof(nome));

        if (series <= 0)
            throw new ArgumentOutOfRangeException(nameof(series), series, "O número de séries deve ser maior que zero.");

        if (reps <= 0)
            throw new ArgumentOutOfRangeException(nameof(reps), reps, "O número de repetições deve ser maior que zero.");

        if (!_idsPorNome.TryGetValue(nome, out var exercicioId))
        {
            throw new InvalidOperationException(
                $"Exercício '{nome}' não encontrado no catálogo de exercícios. " +
                "Cadastre-o em ExerciciosSeedData antes de usá-lo em um modelo.");
        }

        return new ModeloTreinoExercicio
        {
            ExercicioId = exercicioId,
            Series = series,
            Repeticoes = reps,
            Ordem = ordem
        };
    }

    public ModeloTreinoDia Dia(
        string letra,
        string foco,
        int ordem,
        params (string Nome, int Series, int Reps)[] itens) => new()
        {
            Letra = letra,
            FocoMuscular = foco,
            Ordem = ordem,
            Exercicios = itens.Select((it, i) => Ex(it.Nome, it.Series, it.Reps, i)).ToList()
        };
}

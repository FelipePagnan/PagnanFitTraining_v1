using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Data.Seed;

/// <summary>
/// Ajuda a montar ModeloTreinoDia/ModeloTreinoExercicio sem repetir a busca de Id
/// do exercício pelo nome em cada arquivo de seed (Masculino, Feminino, Idosos...).
/// </summary>
public class ModeloTreinoBuilder
{
    private readonly Dictionary<string, int> _idsPorNome;

    public ModeloTreinoBuilder(Dictionary<string, int> idsPorNome)
    {
        _idsPorNome = idsPorNome;
    }

    private ModeloTreinoExercicio Ex(string nome, int series, int reps, int ordem) => new()
    {
        ExercicioId = _idsPorNome[nome],
        Series = series,
        Repeticoes = reps,
        Ordem = ordem
    };

    public ModeloTreinoDia Dia(string letra, string foco, int ordem, params (string Nome, int Series, int Reps)[] itens) => new()
    {
        Letra = letra,
        FocoMuscular = foco,
        Ordem = ordem,
        Exercicios = itens.Select((it, i) => Ex(it.Nome, it.Series, it.Reps, i)).ToList()
    };
}

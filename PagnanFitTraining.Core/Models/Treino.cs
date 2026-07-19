namespace PagnanFitTraining.Core.Models;

/// <summary>
/// Treino de fato pertencente a um usuário — criado do zero ou copiado de um ModeloTreino.
/// </summary>
public class Treino
{
    public int Id { get; set; }
    public int UsuarioId { get; set; }
    public Usuario Usuario { get; set; } = null!;

    public string Nome { get; set; } = string.Empty;
    public int FrequenciaSemanal { get; set; }
    public bool EhFavorito { get; set; } = false;

    /// <summary>Id do ModeloTreino de origem, se este treino veio de um modelo pronto.</summary>
    public int? ModeloTreinoOrigemId { get; set; }

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public List<TreinoDia> Dias { get; set; } = new();
}

public class TreinoDia
{
    public int Id { get; set; }
    public int TreinoId { get; set; }
    public Treino Treino { get; set; } = null!;

    public string Letra { get; set; } = string.Empty;
    public string FocoMuscular { get; set; } = string.Empty;
    public int Ordem { get; set; }

    public string Titulo => FocoMuscular;

    public List<TreinoExercicio> Exercicios { get; set; } = new();
}

public class TreinoExercicio
{
    public int Id { get; set; }
    public int TreinoDiaId { get; set; }
    public TreinoDia TreinoDia { get; set; } = null!;

    public int ExercicioId { get; set; }
    public Exercicio Exercicio { get; set; } = null!;

    public int Series { get; set; }
    public int Repeticoes { get; set; }
    public string? CargaSugerida { get; set; }
    public int Ordem { get; set; }

    public string SeriesRepeticoesTexto => $"{Series}x{Repeticoes}";
}

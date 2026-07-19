namespace PagnanFitTraining.Core.Models;

public enum CategoriaTreino
{
    Masculino,
    Feminino,
    EspecialIdosos
}

public enum NivelTreino
{
    Iniciante,
    Intermediario,
    Avancado
}

public enum ObjetivoTreino
{
    Hipertrofia,
    Forca,
    ResistenciaMuscular,
    Emagrecimento
}

/// <summary>
/// Esboço pronto de treino (ABC, ABCD...) oferecido pelo sistema.
/// Nunca é modificado diretamente pelo usuário — serve como "template" a ser copiado.
/// </summary>
public class ModeloTreino
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;   // "ABC - 3x por semana"
    public int FrequenciaSemanal { get; set; }           // 3

    public CategoriaTreino Categoria { get; set; }
    public NivelTreino Nivel { get; set; }

    // Nulo para a categoria "Treinos Especiais" (idosos), que não se divide por objetivo.
    public ObjetivoTreino? Objetivo { get; set; }

    public List<ModeloTreinoDia> Dias { get; set; } = new();
}

public class ModeloTreinoDia
{
    public int Id { get; set; }
    public int ModeloTreinoId { get; set; }
    public ModeloTreino ModeloTreino { get; set; } = null!;

    public string Letra { get; set; } = string.Empty;
    public string FocoMuscular { get; set; } = string.Empty;
    public int Ordem { get; set; }

    public string Titulo => $"Treino {Letra} — {FocoMuscular}";

    public List<ModeloTreinoExercicio> Exercicios { get; set; } = new();
}

public class ModeloTreinoExercicio
{
    public int Id { get; set; }
    public int ModeloTreinoDiaId { get; set; }
    public ModeloTreinoDia ModeloTreinoDia { get; set; } = null!;

    public int ExercicioId { get; set; }
    public Exercicio Exercicio { get; set; } = null!;

    public int Series { get; set; }
    public int Repeticoes { get; set; }
    public int Ordem { get; set; }

    public string SeriesRepeticoesTexto => $"{Series}x{Repeticoes}";
}

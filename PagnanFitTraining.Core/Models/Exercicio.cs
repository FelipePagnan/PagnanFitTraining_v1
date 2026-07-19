namespace PagnanFitTraining.Core.Models;

/// <summary>
/// Catálogo fixo de exercícios (seed). Não é editável pelo usuário final.
/// </summary>
public class Exercicio
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;          // "Supino reto"
    public string GrupoMuscular { get; set; } = string.Empty;  // "Peito"
    public string? Observacao { get; set; }
}

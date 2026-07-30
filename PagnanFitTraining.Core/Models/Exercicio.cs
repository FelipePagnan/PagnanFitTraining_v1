namespace PagnanFitTraining.Core.Models;

public class Exercicio
{
    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;
    public string GrupoMuscular { get; set; } = string.Empty;
    public string? Observacao { get; set; }

    public bool EhPersonalizado { get; set; }

    public int? UsuarioId { get; set; }
}

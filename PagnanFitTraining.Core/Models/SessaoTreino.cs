namespace PagnanFitTraining.Core.Models;

/// <summary>
/// Registro de uma execução real de um TreinoDia em uma data específica.
/// Estrutura já preparada no banco para a v2 (histórico), sem tela no MVP.
/// </summary>
public class SessaoTreino
{
    public int Id { get; set; }
    public int TreinoDiaId { get; set; }
    public TreinoDia TreinoDia { get; set; } = null!;

    public DateTime Data { get; set; } = DateTime.UtcNow;

    public List<SessaoExercicio> Exercicios { get; set; } = new();
}

public class SessaoExercicio
{
    public int Id { get; set; }
    public int SessaoTreinoId { get; set; }
    public SessaoTreino SessaoTreino { get; set; } = null!;

    public int TreinoExercicioId { get; set; }
    public TreinoExercicio TreinoExercicio { get; set; } = null!;

    public bool Concluido { get; set; }
    public decimal? CargaUtilizada { get; set; }
    public int? RepeticoesRealizadas { get; set; }
}

/// <summary>Um ponto no tempo da evolução de carga de um exercício (não é uma tabela, só um DTO de leitura).</summary>
public class PontoProgressao
{
    public DateTime Data { get; set; }
    public decimal? Carga { get; set; }
    public int? Repeticoes { get; set; }
}

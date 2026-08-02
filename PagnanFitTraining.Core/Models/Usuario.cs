namespace PagnanFitTraining.Core.Models;

public enum GeneroUsuario
{
    Masculino,
    Feminino,
    NaoDeclarado
}

public class Usuario
{
    public const int LimitePerfis = 5;

    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    public GeneroUsuario Genero { get; set; } = GeneroUsuario.NaoDeclarado;

    public string PinHash { get; set; } = string.Empty;

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public List<Treino> Treinos { get; set; } = new();
}

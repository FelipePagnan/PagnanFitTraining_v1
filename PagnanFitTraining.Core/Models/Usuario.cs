namespace PagnanFitTraining.Core.Models;

public enum GeneroUsuario
{
    Masculino,
    Feminino,
    NaoDeclarado
}

public class Usuario
{
    /// <summary>Quantidade máxima de perfis permitidos no mesmo dispositivo.</summary>
    public const int LimitePerfis = 5;

    public int Id { get; set; }
    public string Nome { get; set; } = string.Empty;

    public GeneroUsuario Genero { get; set; } = GeneroUsuario.NaoDeclarado;

    /// <summary>
    /// PIN armazenado como hash (nunca em texto puro), mesmo sendo autenticação local.
    /// </summary>
    public string PinHash { get; set; } = string.Empty;

    public DateTime CriadoEm { get; set; } = DateTime.UtcNow;

    public List<Treino> Treinos { get; set; } = new();
}

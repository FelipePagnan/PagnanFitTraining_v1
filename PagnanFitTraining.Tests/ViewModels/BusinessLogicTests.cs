using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Core.Utils;
using Xunit;

namespace PagnanFitTraining.Tests.ViewModels;

/// <summary>
/// Testa a lógica de filtragem/busca de treinos usada em MeusTreinosViewModel.
/// </summary>
public class MeusTreinosFiltroTests
{
    private readonly List<Treino> _treinos = new()
    {
        new() { Nome = "ABC Hipertrofia", EhFavorito = true },
        new() { Nome = "ABCD Força", EhFavorito = false },
        new() { Nome = "Fullbody", EhFavorito = false },
    };

    private List<Treino> AplicarFiltro(string filtro)
    {
        var termo = filtro?.Trim() ?? string.Empty;
        return termo.Length == 0
            ? _treinos
            : _treinos.Where(t => t.Nome.Contains(termo, StringComparison.OrdinalIgnoreCase)).ToList();
    }

    [Fact]
    public void FiltroVazio_RetornaTodos()
    {
        var resultado = AplicarFiltro("");

        Assert.Equal(3, resultado.Count);
    }

    [Fact]
    public void FiltroPorNome_Encontra()
    {
        var resultado = AplicarFiltro("Fullbody");

        Assert.Single(resultado);
        Assert.Equal("Fullbody", resultado[0].Nome);
    }

    [Fact]
    public void FiltroParcial_EncontraMatches()
    {
        var resultado = AplicarFiltro("ABC");

        Assert.Equal(2, resultado.Count);
    }

    [Fact]
    public void FiltroSemResultado()
    {
        var resultado = AplicarFiltro("Crossfit");

        Assert.Empty(resultado);
    }

    [Fact]
    public void FiltroEhCaseInsensitive()
    {
        var resultado = AplicarFiltro("fullbody");

        Assert.Single(resultado);
    }

    [Fact]
    public void BuscaSemResultado_Flag()
    {
        var todosTreinos = _treinos;
        var filtrados = AplicarFiltro("Inexistente");

        var listaVazia = todosTreinos.Count == 0;
        var buscaSemResultado = !listaVazia && filtrados.Count == 0;

        Assert.False(listaVazia);
        Assert.True(buscaSemResultado);
    }

    [Fact]
    public void ListaRealmenteVazia_Flag()
    {
        var todosTreinos = new List<Treino>();

        var listaVazia = todosTreinos.Count == 0;

        Assert.True(listaVazia);
    }
}

/// <summary>
/// Testa as validações de criação e login de perfil usadas em PerfilViewModel.
/// </summary>
public class PerfilValidacaoTests
{
    #region Validação de PIN

    [Theory]
    [InlineData("1234", true)]
    [InlineData("0000", true)]
    [InlineData("9999", true)]
    public void Pin_Valido(string pin, bool esperadoValido)
    {
        var valido = !string.IsNullOrWhiteSpace(pin) && pin.Length == 4 && pin.All(char.IsDigit);

        Assert.Equal(esperadoValido, valido);
    }

    [Theory]
    [InlineData("", false)]
    [InlineData("12", false)]
    [InlineData("12345", false)]
    [InlineData("abcd", false)]
    [InlineData("12ab", false)]
    [InlineData(null, false)]
    [InlineData("   ", false)]
    public void Pin_Invalido(string? pin, bool esperadoValido)
    {
        var valido = !string.IsNullOrWhiteSpace(pin) && pin!.Length == 4 && pin.All(char.IsDigit);

        Assert.Equal(esperadoValido, valido);
    }

    #endregion

    #region Validação de Nome

    [Theory]
    [InlineData("", false)]
    [InlineData("   ", false)]
    [InlineData(null, false)]
    public void Nome_Vazio_Invalido(string? nome, bool esperadoValido)
    {
        var valido = !string.IsNullOrWhiteSpace(nome);

        Assert.Equal(esperadoValido, valido);
    }

    [Fact]
    public void Nome_Preenchido_Valido()
    {
        Assert.True(!string.IsNullOrWhiteSpace("João"));
    }

    #endregion

    #region Validação de Login (PIN vs Hash)

    [Fact]
    public void Login_PinCorreto_VerificaComHash()
    {
        var pinOriginal = "1234";
        var hashArmazenado = PinHasher.Hash(pinOriginal);

        var pinDigitado = "1234";
        var confere = PinHasher.Hash(pinDigitado) == hashArmazenado;

        Assert.True(confere);
    }

    [Fact]
    public void Login_PinIncorreto_NaoConfere()
    {
        var hashArmazenado = PinHasher.Hash("1234");

        var confere = PinHasher.Hash("5678") == hashArmazenado;

        Assert.False(confere);
    }

    #endregion

    #region Limite de perfis

    [Fact]
    public void PodeAdicionarPerfil_AbaixoDoLimite_True()
    {
        var totalPerfis = 3;
        var podeAdicionar = totalPerfis < Usuario.LimitePerfis;

        Assert.True(podeAdicionar);
    }

    [Fact]
    public void PodeAdicionarPerfil_NoLimite_False()
    {
        var totalPerfis = Usuario.LimitePerfis;
        var podeAdicionar = totalPerfis < Usuario.LimitePerfis;

        Assert.False(podeAdicionar);
    }

    #endregion

    #region Gênero

    [Theory]
    [InlineData("Masculino", GeneroUsuario.Masculino)]
    [InlineData("Feminino", GeneroUsuario.Feminino)]
    [InlineData("NaoDeclarado", GeneroUsuario.NaoDeclarado)]
    public void GeneroSelecionado_ParseCorretamente(string texto, GeneroUsuario esperado)
    {
        var resultado = Enum.Parse<GeneroUsuario>(texto);

        Assert.Equal(esperado, resultado);
    }

    #endregion
}

/// <summary>
/// Testa a lógica de agrupamento de exercícios usada no SelecionarExercicioViewModel.
/// </summary>
public class SelecionarExercicioLogicTests
{
    private readonly List<Exercicio> _exercicios = new()
    {
        new() { Id = 1, Nome = "Supino Reto", GrupoMuscular = "Peito" },
        new() { Id = 2, Nome = "Supino Inclinado", GrupoMuscular = "Peito" },
        new() { Id = 3, Nome = "Remada Curvada", GrupoMuscular = "Costas" },
        new() { Id = 4, Nome = "Agachamento", GrupoMuscular = "Quadríceps" },
    };

    [Fact]
    public void AgruparPorGrupoMuscular_CriaGruposCorretos()
    {
        var grupos = _exercicios
            .GroupBy(e => e.GrupoMuscular)
            .OrderBy(g => g.Key)
            .ToList();

        Assert.Equal(3, grupos.Count);
        Assert.Equal("Costas", grupos[0].Key);
        Assert.Equal("Peito", grupos[1].Key);
        Assert.Equal("Quadríceps", grupos[2].Key);
    }

    [Fact]
    public void FiltrarExercicios_PorNome()
    {
        var filtrados = _exercicios
            .Where(e => e.Nome.Contains("Supino", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.Equal(2, filtrados.Count);
    }

    [Fact]
    public void FiltrarExercicios_PorGrupo()
    {
        var filtrados = _exercicios
            .Where(e => e.GrupoMuscular.Contains("Costas", StringComparison.OrdinalIgnoreCase))
            .ToList();

        Assert.Single(filtrados);
    }

    [Fact]
    public void ListaAchatada_HeaderEExercicios()
    {
        var itens = new List<object>();
        var grupos = _exercicios
            .GroupBy(e => e.GrupoMuscular)
            .OrderBy(g => g.Key);

        foreach (var grupo in grupos)
        {
            itens.Add(grupo.Key); // header
            foreach (var ex in grupo)
                itens.Add(ex);    // exercício
        }

        // 3 headers + 4 exercícios = 7 itens
        Assert.Equal(7, itens.Count);
        Assert.IsType<string>(itens[0]); // header
        Assert.IsType<Exercicio>(itens[1]); // exercício
    }
}

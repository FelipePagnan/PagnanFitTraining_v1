using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Core.Services;
using Xunit;

namespace PagnanFitTraining.Tests.Core;

public class TreinoFactoryTests
{
    #region SugerirLetrasPorFrequencia

    [Theory]
    [InlineData(1, new[] { "A" })]
    [InlineData(2, new[] { "A", "B" })]
    [InlineData(3, new[] { "A", "B", "C" })]
    [InlineData(4, new[] { "A", "B", "C", "D" })]
    [InlineData(5, new[] { "A", "B", "C", "D", "E" })]
    [InlineData(6, new[] { "A", "B", "C", "D", "E", "F" })]
    [InlineData(7, new[] { "A", "B", "C", "D", "E", "F", "G" })]
    public void SugerirLetrasPorFrequencia_RetornaLetrasCorretas(int frequencia, string[] esperadas)
    {
        var letras = TreinoFactory.SugerirLetrasPorFrequencia(frequencia);

        Assert.Equal(esperadas, letras);
    }

    [Fact]
    public void SugerirLetrasPorFrequencia_FrequenciaMaiorQue7_LimitaEm7()
    {
        var letras = TreinoFactory.SugerirLetrasPorFrequencia(10);

        Assert.Equal(7, letras.Count);
    }

    [Fact]
    public void SugerirLetrasPorFrequencia_FrequenciaZero_RetornaListaVazia()
    {
        var letras = TreinoFactory.SugerirLetrasPorFrequencia(0);

        Assert.Empty(letras);
    }

    #endregion

    #region CriarAPartirDeModelo

    [Fact]
    public void CriarAPartirDeModelo_CopiaDadosBasicos()
    {
        var modelo = CriarModeloExemplo();
        var usuarioId = 42;

        var treino = TreinoFactory.CriarAPartirDeModelo(modelo, usuarioId);

        Assert.Equal(usuarioId, treino.UsuarioId);
        Assert.Equal(modelo.Nome, treino.Nome);
        Assert.Equal(modelo.FrequenciaSemanal, treino.FrequenciaSemanal);
        Assert.Equal(modelo.Id, treino.ModeloTreinoOrigemId);
    }

    [Fact]
    public void CriarAPartirDeModelo_IdDoTreinoEhZero()
    {
        var modelo = CriarModeloExemplo();

        var treino = TreinoFactory.CriarAPartirDeModelo(modelo, 1);

        Assert.Equal(0, treino.Id); // novo, ainda não salvo
    }

    [Fact]
    public void CriarAPartirDeModelo_CopiaTodosOsDias()
    {
        var modelo = CriarModeloExemplo();

        var treino = TreinoFactory.CriarAPartirDeModelo(modelo, 1);

        Assert.Equal(modelo.Dias.Count, treino.Dias.Count);
    }

    [Fact]
    public void CriarAPartirDeModelo_MatemLetraEFocoMuscular()
    {
        var modelo = CriarModeloExemplo();

        var treino = TreinoFactory.CriarAPartirDeModelo(modelo, 1);

        for (int i = 0; i < modelo.Dias.Count; i++)
        {
            Assert.Equal(modelo.Dias[i].Letra, treino.Dias[i].Letra);
            Assert.Equal(modelo.Dias[i].FocoMuscular, treino.Dias[i].FocoMuscular);
        }
    }

    [Fact]
    public void CriarAPartirDeModelo_CopiaExerciciosDosDias()
    {
        var modelo = CriarModeloExemplo();

        var treino = TreinoFactory.CriarAPartirDeModelo(modelo, 1);

        var diaA = treino.Dias.First(d => d.Letra == "A");
        Assert.Equal(2, diaA.Exercicios.Count);
        Assert.Equal(10, diaA.Exercicios[0].ExercicioId);
        Assert.Equal(4, diaA.Exercicios[0].Series);
        Assert.Equal(10, diaA.Exercicios[0].Repeticoes);
    }

    [Fact]
    public void CriarAPartirDeModelo_OrdemDosExerciciosPreservada()
    {
        var modelo = CriarModeloExemplo();

        var treino = TreinoFactory.CriarAPartirDeModelo(modelo, 1);

        var diaA = treino.Dias.First(d => d.Letra == "A");
        Assert.Equal(0, diaA.Exercicios[0].Ordem);
        Assert.Equal(1, diaA.Exercicios[1].Ordem);
    }

    [Fact]
    public void CriarAPartirDeModelo_DefineCriadoEm()
    {
        var antes = DateTime.UtcNow.AddSeconds(-1);
        var modelo = CriarModeloExemplo();

        var treino = TreinoFactory.CriarAPartirDeModelo(modelo, 1);

        Assert.True(treino.CriadoEm >= antes);
        Assert.True(treino.CriadoEm <= DateTime.UtcNow.AddSeconds(1));
    }

    #endregion

    #region Duplicar

    [Fact]
    public void Duplicar_NomeRecebeSufixoCopia()
    {
        var original = CriarTreinoExemplo();

        var copia = TreinoFactory.Duplicar(original);

        Assert.EndsWith("(cópia)", copia.Nome);
        Assert.Contains(original.Nome, copia.Nome);
    }

    [Fact]
    public void Duplicar_MantemUsuarioId()
    {
        var original = CriarTreinoExemplo();

        var copia = TreinoFactory.Duplicar(original);

        Assert.Equal(original.UsuarioId, copia.UsuarioId);
    }

    [Fact]
    public void Duplicar_NaoHerdaFavorito()
    {
        var original = CriarTreinoExemplo();
        original.EhFavorito = true;

        var copia = TreinoFactory.Duplicar(original);

        Assert.False(copia.EhFavorito);
    }

    [Fact]
    public void Duplicar_IdDaCopiaEhZero()
    {
        var original = CriarTreinoExemplo();
        original.Id = 99;

        var copia = TreinoFactory.Duplicar(original);

        Assert.Equal(0, copia.Id);
    }

    [Fact]
    public void Duplicar_CopiaTodosOsDiasEExercicios()
    {
        var original = CriarTreinoExemplo();

        var copia = TreinoFactory.Duplicar(original);

        Assert.Equal(original.Dias.Count, copia.Dias.Count);
        for (int i = 0; i < original.Dias.Count; i++)
        {
            Assert.Equal(original.Dias[i].Exercicios.Count, copia.Dias[i].Exercicios.Count);
        }
    }

    [Fact]
    public void Duplicar_MantemFrequenciaSemanal()
    {
        var original = CriarTreinoExemplo();

        var copia = TreinoFactory.Duplicar(original);

        Assert.Equal(original.FrequenciaSemanal, copia.FrequenciaSemanal);
    }

    [Fact]
    public void Duplicar_MantemModeloTreinoOrigemId()
    {
        var original = CriarTreinoExemplo();
        original.ModeloTreinoOrigemId = 5;

        var copia = TreinoFactory.Duplicar(original);

        Assert.Equal(5, copia.ModeloTreinoOrigemId);
    }

    #endregion

    #region Helpers

    private static ModeloTreino CriarModeloExemplo() => new()
    {
        Id = 1,
        Nome = "ABC Hipertrofia",
        FrequenciaSemanal = 3,
        Categoria = CategoriaTreino.Masculino,
        Nivel = NivelTreino.Iniciante,
        Objetivo = ObjetivoTreino.Hipertrofia,
        Dias = new List<ModeloTreinoDia>
        {
            new()
            {
                Letra = "A", FocoMuscular = "Peito e Tríceps", Ordem = 0,
                Exercicios = new List<ModeloTreinoExercicio>
                {
                    new() { ExercicioId = 10, Series = 4, Repeticoes = 10, Ordem = 0 },
                    new() { ExercicioId = 11, Series = 3, Repeticoes = 12, Ordem = 1 },
                }
            },
            new()
            {
                Letra = "B", FocoMuscular = "Costas e Bíceps", Ordem = 1,
                Exercicios = new List<ModeloTreinoExercicio>
                {
                    new() { ExercicioId = 20, Series = 4, Repeticoes = 10, Ordem = 0 },
                }
            }
        }
    };

    private static Treino CriarTreinoExemplo() => new()
    {
        Id = 5,
        UsuarioId = 1,
        Nome = "Meu treino",
        FrequenciaSemanal = 3,
        EhFavorito = false,
        Dias = new List<TreinoDia>
        {
            new()
            {
                Letra = "A", FocoMuscular = "Peito", Ordem = 0,
                Exercicios = new List<TreinoExercicio>
                {
                    new() { ExercicioId = 10, Series = 4, Repeticoes = 10, Ordem = 0 },
                }
            },
            new()
            {
                Letra = "B", FocoMuscular = "Costas", Ordem = 1,
                Exercicios = new List<TreinoExercicio>
                {
                    new() { ExercicioId = 20, Series = 3, Repeticoes = 12, Ordem = 0 },
                }
            },
        }
    };

    #endregion
}

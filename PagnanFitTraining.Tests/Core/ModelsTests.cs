using PagnanFitTraining.Core.Models;
using Xunit;

namespace PagnanFitTraining.Tests.Core;

public class ModelsTests
{
    #region Usuario

    [Fact]
    public void Usuario_LimitePerfis_EhCinco()
    {
        Assert.Equal(5, Usuario.LimitePerfis);
    }

    [Fact]
    public void Usuario_ValoresPadrao()
    {
        var usuario = new Usuario();

        Assert.Equal(string.Empty, usuario.Nome);
        Assert.Equal(GeneroUsuario.NaoDeclarado, usuario.Genero);
        Assert.NotEqual(default, usuario.CriadoEm);
        Assert.NotNull(usuario.Treinos);
        Assert.Empty(usuario.Treinos);
    }

    #endregion

    #region Exercicio

    [Fact]
    public void Exercicio_PropriedadesPadrao()
    {
        var ex = new Exercicio();

        Assert.Equal(string.Empty, ex.Nome);
        Assert.Equal(string.Empty, ex.GrupoMuscular);
        Assert.Null(ex.Observacao);
    }

    #endregion

    #region TreinoExercicio

    [Fact]
    public void TreinoExercicio_SeriesRepeticoesTexto_FormatoCorreto()
    {
        var te = new TreinoExercicio { Series = 4, Repeticoes = 10 };

        Assert.Equal("4x10", te.SeriesRepeticoesTexto);
    }

    [Theory]
    [InlineData(3, 12, "3x12")]
    [InlineData(1, 1, "1x1")]
    [InlineData(5, 20, "5x20")]
    public void TreinoExercicio_SeriesRepeticoesTexto_Variados(int series, int reps, string esperado)
    {
        var te = new TreinoExercicio { Series = series, Repeticoes = reps };

        Assert.Equal(esperado, te.SeriesRepeticoesTexto);
    }

    #endregion

    #region ModeloTreinoExercicio

    [Fact]
    public void ModeloTreinoExercicio_SeriesRepeticoesTexto()
    {
        var mte = new ModeloTreinoExercicio { Series = 3, Repeticoes = 15 };

        Assert.Equal("3x15", mte.SeriesRepeticoesTexto);
    }

    #endregion

    #region ModeloTreinoDia

    [Fact]
    public void ModeloTreinoDia_Titulo_CombinaLetraEFoco()
    {
        var dia = new ModeloTreinoDia { Letra = "A", FocoMuscular = "Peito e Tríceps" };

        Assert.Equal("Treino A — Peito e Tríceps", dia.Titulo);
    }

    #endregion

    #region TreinoDia

    [Fact]
    public void TreinoDia_Titulo_RetornaFocoMuscular()
    {
        var dia = new TreinoDia { Letra = "B", FocoMuscular = "Costas" };

        Assert.Equal("Costas", dia.Titulo);
    }

    #endregion

    #region Treino

    [Fact]
    public void Treino_ValoresPadrao()
    {
        var treino = new Treino();

        Assert.Equal(0, treino.Id);
        Assert.Equal(string.Empty, treino.Nome);
        Assert.False(treino.EhFavorito);
        Assert.Null(treino.ModeloTreinoOrigemId);
        Assert.NotNull(treino.Dias);
        Assert.Empty(treino.Dias);
    }

    #endregion

    #region SessaoExercicio

    [Fact]
    public void SessaoExercicio_ValoresPadrao()
    {
        var se = new SessaoExercicio();

        Assert.False(se.Concluido);
        Assert.Null(se.CargaUtilizada);
        Assert.Null(se.RepeticoesRealizadas);
    }

    #endregion

    #region PontoProgressao

    [Fact]
    public void PontoProgressao_PropriedadesNulas()
    {
        var ponto = new PontoProgressao();

        Assert.Null(ponto.Carga);
        Assert.Null(ponto.Repeticoes);
    }

    #endregion

    #region Enums

    [Fact]
    public void CategoriaTreino_TemTresValores()
    {
        var valores = Enum.GetValues<CategoriaTreino>();
        Assert.Equal(3, valores.Length);
    }

    [Fact]
    public void NivelTreino_TemTresValores()
    {
        var valores = Enum.GetValues<NivelTreino>();
        Assert.Equal(3, valores.Length);
    }

    [Fact]
    public void ObjetivoTreino_TemQuatroValores()
    {
        var valores = Enum.GetValues<ObjetivoTreino>();
        Assert.Equal(4, valores.Length);
    }

    [Fact]
    public void GeneroUsuario_TemTresValores()
    {
        var valores = Enum.GetValues<GeneroUsuario>();
        Assert.Equal(3, valores.Length);
    }

    #endregion
}

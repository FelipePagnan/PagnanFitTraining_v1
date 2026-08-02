using PagnanFitTraining.Data.Seed;
using Xunit;

namespace PagnanFitTraining.Tests.Data;

public class ExerciciosSeedDataTests
{
    [Fact]
    public void Obter_RetornaListaNaoVazia()
    {
        var exercicios = ExerciciosSeedData.Obter();

        Assert.NotEmpty(exercicios);
    }

    [Fact]
    public void Obter_TodosTemNome()
    {
        var exercicios = ExerciciosSeedData.Obter();

        Assert.All(exercicios, e => Assert.False(string.IsNullOrWhiteSpace(e.Nome)));
    }

    [Fact]
    public void Obter_TodosTemGrupoMuscular()
    {
        var exercicios = ExerciciosSeedData.Obter();

        Assert.All(exercicios, e => Assert.False(string.IsNullOrWhiteSpace(e.GrupoMuscular)));
    }

    [Fact]
    public void Obter_NomesUnicos()
    {
        var exercicios = ExerciciosSeedData.Obter();
        var nomes = exercicios.Select(e => e.Nome).ToList();

        Assert.Equal(nomes.Count, nomes.Distinct().Count());
    }

    [Fact]
    public void Obter_ContemGruposPrincipais()
    {
        var exercicios = ExerciciosSeedData.Obter();
        var grupos = exercicios.Select(e => e.GrupoMuscular).Distinct().ToHashSet();

        Assert.Contains("Peito", grupos);
        Assert.Contains("Costas", grupos);
        Assert.Contains("Quadríceps", grupos);
        Assert.Contains("Bíceps", grupos);
        Assert.Contains("Tríceps", grupos);
        Assert.Contains("Ombro", grupos);
        Assert.Contains("Abdômen", grupos);
    }
}

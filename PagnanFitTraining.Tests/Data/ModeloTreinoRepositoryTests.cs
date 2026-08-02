using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Data.Repositories;
using PagnanFitTraining.Tests.Helpers;
using Xunit;

namespace PagnanFitTraining.Tests.Data;

public class ModeloTreinoRepositoryTests : IDisposable
{
    private readonly TestDbContextFactory _factory;
    private readonly ModeloTreinoRepository _repo;

    public ModeloTreinoRepositoryTests()
    {
        _factory = new TestDbContextFactory();
        _repo = new ModeloTreinoRepository(_factory);
    }

    public void Dispose() => _factory.Dispose();

    private async Task<List<Exercicio>> SeedExerciciosAsync()
    {
        using var db = _factory.CreateDbContext();
        return await TestDataHelper.CriarExerciciosAsync(db);
    }

    [Fact]
    public async Task ListarTodosAsync_SemDados_RetornaVazio()
    {
        var resultado = await _repo.ListarTodosAsync();

        Assert.Empty(resultado);
    }

    [Fact]
    public async Task ListarTodosAsync_ComModelos_RetornaOrdenadoPorFrequencia()
    {
        var exercicios = await SeedExerciciosAsync();
        using (var db = _factory.CreateDbContext())
        {
            await TestDataHelper.CriarModeloTreinoAsync(db, exercicios);
            // Cria um segundo modelo com frequência diferente
            db.ModelosTreino.Add(new ModeloTreino
            {
                Nome = "ABCD Força",
                FrequenciaSemanal = 4,
                Categoria = CategoriaTreino.Masculino,
                Nivel = NivelTreino.Intermediario,
                Objetivo = ObjetivoTreino.Forca
            });
            await db.SaveChangesAsync();
        }

        var resultado = await _repo.ListarTodosAsync();

        Assert.Equal(2, resultado.Count);
        Assert.True(resultado[0].FrequenciaSemanal <= resultado[1].FrequenciaSemanal);
    }

    [Fact]
    public async Task ListarPorFiltroAsync_FiltraPorCategoriaENivel()
    {
        var exercicios = await SeedExerciciosAsync();
        using (var db = _factory.CreateDbContext())
        {
            await TestDataHelper.CriarModeloTreinoAsync(db, exercicios); // Masculino, Iniciante, Hipertrofia
            db.ModelosTreino.Add(new ModeloTreino
            {
                Nome = "Feminino Avançado",
                FrequenciaSemanal = 5,
                Categoria = CategoriaTreino.Feminino,
                Nivel = NivelTreino.Avancado,
                Objetivo = ObjetivoTreino.Emagrecimento
            });
            await db.SaveChangesAsync();
        }

        var resultado = await _repo.ListarPorFiltroAsync(
            CategoriaTreino.Masculino, NivelTreino.Iniciante, ObjetivoTreino.Hipertrofia);

        Assert.Single(resultado);
        Assert.Equal("ABC Hipertrofia", resultado[0].Nome);
    }

    [Fact]
    public async Task ListarPorFiltroAsync_ObjetivoNulo_IgnoraFiltroObjetivo()
    {
        var exercicios = await SeedExerciciosAsync();
        using (var db = _factory.CreateDbContext())
        {
            await TestDataHelper.CriarModeloTreinoAsync(db, exercicios);
            db.ModelosTreino.Add(new ModeloTreino
            {
                Nome = "Outro Iniciante",
                FrequenciaSemanal = 4,
                Categoria = CategoriaTreino.Masculino,
                Nivel = NivelTreino.Iniciante,
                Objetivo = ObjetivoTreino.Forca
            });
            await db.SaveChangesAsync();
        }

        var resultado = await _repo.ListarPorFiltroAsync(
            CategoriaTreino.Masculino, NivelTreino.Iniciante, null);

        Assert.Equal(2, resultado.Count);
    }

    [Fact]
    public async Task ListarPorCategoriaAsync_FiltraSoPorCategoria()
    {
        var exercicios = await SeedExerciciosAsync();
        using (var db = _factory.CreateDbContext())
        {
            await TestDataHelper.CriarModeloTreinoAsync(db, exercicios); // Masculino
            db.ModelosTreino.Add(new ModeloTreino
            {
                Nome = "Feminino",
                FrequenciaSemanal = 3,
                Categoria = CategoriaTreino.Feminino,
                Nivel = NivelTreino.Iniciante,
                Objetivo = ObjetivoTreino.Hipertrofia
            });
            await db.SaveChangesAsync();
        }

        var resultado = await _repo.ListarPorCategoriaAsync(CategoriaTreino.Masculino);

        Assert.Single(resultado);
        Assert.All(resultado, m => Assert.Equal(CategoriaTreino.Masculino, m.Categoria));
    }

    [Fact]
    public async Task ObterPorIdComDetalhesAsync_CarregaDiasEExercicios()
    {
        var exercicios = await SeedExerciciosAsync();
        ModeloTreino modelo;
        using (var db = _factory.CreateDbContext())
            modelo = await TestDataHelper.CriarModeloTreinoAsync(db, exercicios);

        var resultado = await _repo.ObterPorIdComDetalhesAsync(modelo.Id);

        Assert.NotNull(resultado);
        Assert.Equal(2, resultado.Dias.Count);
        Assert.True(resultado.Dias.All(d => d.Exercicios.Count > 0));
        Assert.NotNull(resultado.Dias[0].Exercicios[0].Exercicio);
        Assert.False(string.IsNullOrEmpty(resultado.Dias[0].Exercicios[0].Exercicio.Nome));
    }

    [Fact]
    public async Task ObterPorIdComDetalhesAsync_IdInexistente_RetornaNull()
    {
        var resultado = await _repo.ObterPorIdComDetalhesAsync(999);

        Assert.Null(resultado);
    }
}

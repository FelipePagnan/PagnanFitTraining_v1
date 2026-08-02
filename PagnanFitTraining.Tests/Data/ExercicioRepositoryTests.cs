using PagnanFitTraining.Data.Repositories;
using PagnanFitTraining.Tests.Helpers;
using Xunit;

namespace PagnanFitTraining.Tests.Data;

public class ExercicioRepositoryTests : IDisposable
{
    private readonly TestDbContextFactory _factory;
    private readonly ExercicioRepository _repo;

    public ExercicioRepositoryTests()
    {
        _factory = new TestDbContextFactory();
        _repo = new ExercicioRepository(_factory);
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task ListarTodosAsync_SemDados_RetornaListaVazia()
    {
        var resultado = await _repo.ListarTodosAsync();

        Assert.Empty(resultado);
    }

    [Fact]
    public async Task ListarTodosAsync_ComDados_RetornaOrdenados()
    {
        using (var db = _factory.CreateDbContext())
            await TestDataHelper.CriarExerciciosAsync(db);

        var resultado = await _repo.ListarTodosAsync();

        Assert.True(resultado.Count >= 9);
        // Verifica que está ordenado por GrupoMuscular
        for (int i = 1; i < resultado.Count; i++)
        {
            Assert.True(
                string.Compare(resultado[i - 1].GrupoMuscular, resultado[i].GrupoMuscular, StringComparison.Ordinal) <= 0
                || (resultado[i - 1].GrupoMuscular == resultado[i].GrupoMuscular));
        }
    }

    [Fact]
    public async Task BuscarPorNomeOuGrupoAsync_PorNome_Encontra()
    {
        using (var db = _factory.CreateDbContext())
            await TestDataHelper.CriarExerciciosAsync(db);

        var resultado = await _repo.BuscarPorNomeOuGrupoAsync("Supino");

        Assert.NotEmpty(resultado);
        Assert.All(resultado, e => Assert.Contains("Supino", e.Nome));
    }

    [Fact]
    public async Task BuscarPorNomeOuGrupoAsync_PorGrupo_Encontra()
    {
        using (var db = _factory.CreateDbContext())
            await TestDataHelper.CriarExerciciosAsync(db);

        var resultado = await _repo.BuscarPorNomeOuGrupoAsync("Costas");

        Assert.NotEmpty(resultado);
        Assert.All(resultado, e => Assert.Equal("Costas", e.GrupoMuscular));
    }

    [Fact]
    public async Task BuscarPorNomeOuGrupoAsync_TermoInexistente_RetornaVazio()
    {
        using (var db = _factory.CreateDbContext())
            await TestDataHelper.CriarExerciciosAsync(db);

        var resultado = await _repo.BuscarPorNomeOuGrupoAsync("Natação");

        Assert.Empty(resultado);
    }

    [Fact]
    public async Task BuscarPorNomeOuGrupoAsync_CaseInsensitive()
    {
        using (var db = _factory.CreateDbContext())
            await TestDataHelper.CriarExerciciosAsync(db);

        var resultado = await _repo.BuscarPorNomeOuGrupoAsync("supino reto");

        Assert.NotEmpty(resultado);
    }
}

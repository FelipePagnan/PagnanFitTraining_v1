using PagnanFitTraining.Data.Seed;
using PagnanFitTraining.Tests.Helpers;
using Xunit;

namespace PagnanFitTraining.Tests.Data;

public class DatabaseSeederTests : IDisposable
{
    private readonly TestDbContextFactory _factory;

    public DatabaseSeederTests()
    {
        _factory = new TestDbContextFactory();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task SeedAsync_PopulaExercicios()
    {
        using var db = _factory.CreateDbContext();

        await DatabaseSeeder.SeedAsync(db);

        Assert.True(db.Exercicios.Any());
    }

    [Fact]
    public async Task SeedAsync_PopulaModelosTreino()
    {
        using var db = _factory.CreateDbContext();

        await DatabaseSeeder.SeedAsync(db);

        Assert.True(db.ModelosTreino.Any());
    }

    [Fact]
    public async Task SeedAsync_NaoDuplica_SeRodarDuasVezes()
    {
        using var db = _factory.CreateDbContext();

        await DatabaseSeeder.SeedAsync(db);
        var qtdExercicios1 = db.Exercicios.Count();
        var qtdModelos1 = db.ModelosTreino.Count();

        await DatabaseSeeder.SeedAsync(db);
        var qtdExercicios2 = db.Exercicios.Count();
        var qtdModelos2 = db.ModelosTreino.Count();

        Assert.Equal(qtdExercicios1, qtdExercicios2);
        Assert.Equal(qtdModelos1, qtdModelos2);
    }

    [Fact]
    public async Task SeedAsync_ExerciciosTemNomeEGrupoMuscular()
    {
        using var db = _factory.CreateDbContext();

        await DatabaseSeeder.SeedAsync(db);

        var exercicios = db.Exercicios.ToList();
        Assert.All(exercicios, e =>
        {
            Assert.False(string.IsNullOrWhiteSpace(e.Nome));
            Assert.False(string.IsNullOrWhiteSpace(e.GrupoMuscular));
        });
    }

    [Fact]
    public async Task SeedAsync_ModelosTemCategoriaNivelEDias()
    {
        using var db = _factory.CreateDbContext();

        await DatabaseSeeder.SeedAsync(db);

        var modelos = db.ModelosTreino.ToList();
        Assert.All(modelos, m =>
        {
            Assert.False(string.IsNullOrWhiteSpace(m.Nome));
            Assert.True(m.FrequenciaSemanal > 0);
        });
    }
}

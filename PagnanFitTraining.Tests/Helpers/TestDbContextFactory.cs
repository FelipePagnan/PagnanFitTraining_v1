using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using PagnanFitTraining.Data;

namespace PagnanFitTraining.Tests.Helpers;

/// <summary>
/// Fábrica de DbContext para testes de integração. Usa SQLite in-memory com
/// uma conexão compartilhada que permanece aberta durante toda a vida do teste,
/// garantindo que o banco não seja descartado entre criações de contexto.
/// Implementa IDisposable para liberar a conexão ao final.
/// </summary>
public class TestDbContextFactory : IDbContextFactory<AppDbContext>, IDisposable
{
    private readonly SqliteConnection _connection;
    private readonly DbContextOptions<AppDbContext> _options;

    public TestDbContextFactory()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        _options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        // Cria o esquema uma vez
        using var db = new AppDbContext(_options);
        db.Database.EnsureCreated();
    }

    public AppDbContext CreateDbContext()
    {
        return new AppDbContext(_options);
    }

    public void Dispose()
    {
        _connection.Dispose();
    }
}

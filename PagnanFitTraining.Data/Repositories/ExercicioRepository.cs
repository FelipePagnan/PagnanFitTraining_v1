using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace PagnanFitTraining.Data.Repositories;

public class ExercicioRepository : IExercicioRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public ExercicioRepository(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<List<Exercicio>> ListarTodosAsync()
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.Exercicios
            .AsNoTracking()
            .OrderBy(e => e.GrupoMuscular)
            .ThenBy(e => e.Nome)
            .ToListAsync();
    }

    public async Task<List<Exercicio>> BuscarPorNomeOuGrupoAsync(string termo)
    {
        using var db = _dbContextFactory.CreateDbContext();

        termo = termo.Trim().ToLower();

        return await db.Exercicios
            .AsNoTracking()
            .Where(e => e.Nome.ToLower().Contains(termo) || e.GrupoMuscular.ToLower().Contains(termo))
            .OrderBy(e => e.Nome)
            .ToListAsync();
    }
}

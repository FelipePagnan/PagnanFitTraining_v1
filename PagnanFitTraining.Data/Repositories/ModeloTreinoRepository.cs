using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace PagnanFitTraining.Data.Repositories;

public class ModeloTreinoRepository : IModeloTreinoRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public ModeloTreinoRepository(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<List<ModeloTreino>> ListarTodosAsync()
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.ModelosTreino
            .AsNoTracking()
            .OrderBy(m => m.FrequenciaSemanal)
            .ToListAsync();
    }

    public async Task<List<ModeloTreino>> ListarPorFiltroAsync(CategoriaTreino categoria, NivelTreino nivel, ObjetivoTreino? objetivo)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var query = db.ModelosTreino
            .AsNoTracking()
            .Where(m => m.Categoria == categoria && m.Nivel == nivel);

        if (objetivo is not null)
            query = query.Where(m => m.Objetivo == objetivo);

        return await query
            .OrderBy(m => m.FrequenciaSemanal)
            .ToListAsync();
    }

    public async Task<List<ModeloTreino>> ListarPorCategoriaAsync(CategoriaTreino categoria)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.ModelosTreino
            .AsNoTracking()
            .Where(m => m.Categoria == categoria)
            .OrderBy(m => m.Nivel)
            .ThenBy(m => m.Objetivo)
            .ThenBy(m => m.FrequenciaSemanal)
            .ToListAsync();
    }

    public async Task<ModeloTreino?> ObterPorIdComDetalhesAsync(int id)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.ModelosTreino
            .AsNoTracking()
            .Include(m => m.Dias)
                .ThenInclude(d => d.Exercicios)
                    .ThenInclude(e => e.Exercicio)
            .FirstOrDefaultAsync(m => m.Id == id);
    }
}

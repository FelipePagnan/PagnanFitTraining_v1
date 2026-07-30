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

    public async Task<List<Exercicio>> ListarParaUsuarioAsync(int usuarioId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.Exercicios
            .AsNoTracking()
            .Where(e => e.UsuarioId == null || e.UsuarioId == usuarioId)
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

    public async Task<Exercicio> CriarPersonalizadoAsync(string nome, string grupoMuscular, int usuarioId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var exercicio = new Exercicio
        {
            Nome = nome.Trim(),
            GrupoMuscular = grupoMuscular.Trim(),
            EhPersonalizado = true,
            UsuarioId = usuarioId
        };

        db.Exercicios.Add(exercicio);
        await db.SaveChangesAsync();

        return exercicio;
    }

    public async Task<Exercicio?> AtualizarPersonalizadoAsync(int exercicioId, string nome, string grupoMuscular, int usuarioId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var exercicio = await db.Exercicios
            .FirstOrDefaultAsync(e => e.Id == exercicioId
                                       && e.EhPersonalizado
                                       && e.UsuarioId == usuarioId);

        if (exercicio is null)
            return null;

        exercicio.Nome = nome.Trim();
        exercicio.GrupoMuscular = grupoMuscular.Trim();

        await db.SaveChangesAsync();
        return exercicio;
    }

    public async Task<bool> EstaEmUsoAsync(int exercicioId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var emTreino = await db.TreinosExercicio.AnyAsync(te => te.ExercicioId == exercicioId);
        if (emTreino)
            return true;

        return await db.ModelosTreinoExercicio.AnyAsync(me => me.ExercicioId == exercicioId);
    }

    public async Task<bool> ExcluirPersonalizadoAsync(int exercicioId, int usuarioId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var exercicio = await db.Exercicios
            .FirstOrDefaultAsync(e => e.Id == exercicioId
                                       && e.EhPersonalizado
                                       && e.UsuarioId == usuarioId);

        if (exercicio is null)
            return false;

        db.Exercicios.Remove(exercicio);
        await db.SaveChangesAsync();
        return true;
    }
}

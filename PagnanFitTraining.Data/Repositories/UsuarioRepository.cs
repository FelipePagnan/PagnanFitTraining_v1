using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace PagnanFitTraining.Data.Repositories;

public class UsuarioRepository : IUsuarioRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public UsuarioRepository(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<List<Usuario>> ListarTodosAsync()
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.Usuarios
            .AsNoTracking()
            .OrderBy(u => u.CriadoEm)
            .ToListAsync();
    }

    public async Task<Usuario?> ObterPorIdAsync(int id)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.Usuarios.AsNoTracking().FirstOrDefaultAsync(u => u.Id == id);
    }

    public async Task<Usuario> CriarAsync(Usuario usuario)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var totalPerfis = await db.Usuarios.CountAsync();
        if (totalPerfis >= Usuario.LimitePerfis)
        {
            throw new InvalidOperationException(
                $"Limite de {Usuario.LimitePerfis} perfis atingido neste dispositivo.");
        }

        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
        return usuario;
    }

    public async Task AtualizarAsync(Usuario usuario)
    {
        using var db = _dbContextFactory.CreateDbContext();

        db.Usuarios.Update(usuario);
        await db.SaveChangesAsync();
    }

    public async Task ExcluirAsync(int id)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var usuario = await db.Usuarios
            .Include(u => u.Treinos)
                .ThenInclude(t => t.Dias)
                    .ThenInclude(d => d.Exercicios)
            .FirstOrDefaultAsync(u => u.Id == id);

        if (usuario is null)
            return;

        var treinoDiaIds = usuario.Treinos
            .SelectMany(t => t.Dias)
            .Select(d => d.Id)
            .ToList();

        if (treinoDiaIds.Count > 0)
        {
            var sessoes = await db.SessoesTreino
                .Include(s => s.Exercicios)
                .Where(s => treinoDiaIds.Contains(s.TreinoDiaId))
                .ToListAsync();

            db.SessoesTreino.RemoveRange(sessoes);
        }
        
        var exerciciosPessoais = await db.Exercicios
            .Where(e => e.UsuarioId == id)
            .ToListAsync();

        if (exerciciosPessoais.Count > 0)
            db.Exercicios.RemoveRange(exerciciosPessoais);

        db.Usuarios.Remove(usuario);
        await db.SaveChangesAsync();
    }
}

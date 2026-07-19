using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace PagnanFitTraining.Data.Repositories;

public class SessaoTreinoRepository : ISessaoTreinoRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public SessaoTreinoRepository(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<SessaoTreino> IniciarOuRetomarSessaoAsync(int treinoDiaId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var hoje = DateTime.UtcNow.Date;

        // Já existe uma sessão de hoje pra esse dia de treino? Se sim, e ainda não
        // está completa, retoma ela em vez de criar outra (evita duplicar ao reabrir
        // a tela sem querer).
        var sessaoExistente = await db.SessoesTreino
            .AsNoTracking()
            .Include(s => s.Exercicios)
            .Where(s => s.TreinoDiaId == treinoDiaId && s.Data.Date == hoje)
            .OrderByDescending(s => s.Id)
            .FirstOrDefaultAsync();

        if (sessaoExistente is not null && sessaoExistente.Exercicios.Any(e => !e.Concluido))
            return sessaoExistente;

        var treinoDia = await db.TreinosDia
            .AsNoTracking()
            .Include(d => d.Exercicios)
            .FirstOrDefaultAsync(d => d.Id == treinoDiaId);

        if (treinoDia is null)
            throw new InvalidOperationException("Dia de treino não encontrado.");

        var novaSessao = new SessaoTreino
        {
            TreinoDiaId = treinoDiaId,
            Data = DateTime.UtcNow,
            Exercicios = treinoDia.Exercicios
                .OrderBy(e => e.Ordem)
                .Select(e => new SessaoExercicio
                {
                    TreinoExercicioId = e.Id,
                    Concluido = false
                })
                .ToList()
        };

        db.SessoesTreino.Add(novaSessao);
        await db.SaveChangesAsync();

        return novaSessao;
    }

    public async Task<SessaoTreino?> ObterComDetalhesAsync(int sessaoTreinoId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.SessoesTreino
            .AsNoTracking()
            .Include(s => s.TreinoDia)
            .Include(s => s.Exercicios)
                .ThenInclude(e => e.TreinoExercicio)
                    .ThenInclude(te => te.Exercicio)
            .FirstOrDefaultAsync(s => s.Id == sessaoTreinoId);
    }

    public async Task<int> AtualizarExercicioAsync(int sessaoExercicioId, bool concluido, decimal? carga, int? repeticoes)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.SessoesExercicio
            .Where(e => e.Id == sessaoExercicioId)
            .ExecuteUpdateAsync(s => s
                .SetProperty(e => e.Concluido, concluido)
                .SetProperty(e => e.CargaUtilizada, carga)
                .SetProperty(e => e.RepeticoesRealizadas, repeticoes));
    }

    public async Task<List<SessaoTreino>> ListarHistoricoPorTreinoAsync(int treinoId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.SessoesTreino
            .AsNoTracking()
            .Include(s => s.TreinoDia)
            .Include(s => s.Exercicios)
            .Where(s => s.TreinoDia.TreinoId == treinoId)
            .OrderByDescending(s => s.Data)
            .ToListAsync();
    }

    public async Task<List<Exercicio>> ListarExerciciosComHistoricoAsync(int usuarioId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var idsComHistorico = await db.SessoesExercicio
            .AsNoTracking()
            .Where(se => se.Concluido
                && se.CargaUtilizada != null
                && se.TreinoExercicio.TreinoDia.Treino.UsuarioId == usuarioId)
            .Select(se => se.TreinoExercicio.ExercicioId)
            .Distinct()
            .ToListAsync();

        return await db.Exercicios
            .AsNoTracking()
            .Where(e => idsComHistorico.Contains(e.Id))
            .OrderBy(e => e.Nome)
            .ToListAsync();
    }

    public async Task<List<PontoProgressao>> ObterProgressaoAsync(int usuarioId, int exercicioId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.SessoesExercicio
            .AsNoTracking()
            .Where(se => se.Concluido
                && se.CargaUtilizada != null
                && se.TreinoExercicio.ExercicioId == exercicioId
                && se.TreinoExercicio.TreinoDia.Treino.UsuarioId == usuarioId)
            .OrderBy(se => se.SessaoTreino.Data)
            .Select(se => new PontoProgressao
            {
                Data = se.SessaoTreino.Data,
                Carga = se.CargaUtilizada,
                Repeticoes = se.RepeticoesRealizadas
            })
            .ToListAsync();
    }

    public async Task<decimal?> ObterRecordeCargaAsync(int usuarioId, int exercicioId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.SessoesExercicio
            .AsNoTracking()
            .Where(se => se.Concluido
                && se.CargaUtilizada != null
                && se.TreinoExercicio.ExercicioId == exercicioId
                && se.TreinoExercicio.TreinoDia.Treino.UsuarioId == usuarioId)
            .Select(se => se.CargaUtilizada)
            .MaxAsync();
    }
}

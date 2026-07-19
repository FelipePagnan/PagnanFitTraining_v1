using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace PagnanFitTraining.Data.Repositories;

public class TreinoRepository : ITreinoRepository
{
    private readonly IDbContextFactory<AppDbContext> _dbContextFactory;

    public TreinoRepository(IDbContextFactory<AppDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public async Task<List<Treino>> ListarPorUsuarioAsync(int usuarioId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.Treinos
            .AsNoTracking()
            .Where(t => t.UsuarioId == usuarioId)
            .OrderByDescending(t => t.EhFavorito)
            .ThenByDescending(t => t.CriadoEm)
            .ToListAsync();
    }

    public async Task AlternarFavoritoAsync(int treinoId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var favoritoAtual = await db.Treinos
            .AsNoTracking()
            .Where(t => t.Id == treinoId)
            .Select(t => t.EhFavorito)
            .FirstOrDefaultAsync();

        await db.Treinos
            .Where(t => t.Id == treinoId)
            .ExecuteUpdateAsync(s => s.SetProperty(t => t.EhFavorito, !favoritoAtual));
    }

    public async Task<Treino?> ObterPorIdComDetalhesAsync(int treinoId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        return await db.Treinos
            .AsNoTracking()
            .Include(t => t.Dias)
                .ThenInclude(d => d.Exercicios)
                    .ThenInclude(e => e.Exercicio)
            .FirstOrDefaultAsync(t => t.Id == treinoId);
    }

    public async Task<Treino> SalvarAsync(Treino treino)
    {
        using var db = _dbContextFactory.CreateDbContext();

        if (treino.Id == 0)
            db.Treinos.Add(treino);
        else
            db.Treinos.Update(treino);

        await db.SaveChangesAsync();
        return treino;
    }

    public async Task<Treino?> AtualizarComDiasAsync(int treinoId, string nome, int frequenciaSemanal, List<TreinoDia> novosDias)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var treino = await db.Treinos
            .Include(t => t.Dias)
                .ThenInclude(d => d.Exercicios)
            .FirstOrDefaultAsync(t => t.Id == treinoId);

        if (treino is null)
            return null;

        treino.Nome = nome;
        treino.FrequenciaSemanal = frequenciaSemanal;

        // Casa os dias/exercícios que já existem (por Letra e por ExercicioId) pra
        // manter os mesmos registros no banco em vez de apagar e recriar tudo —
        // isso preserva o histórico de execuções (SessaoExercicio) que aponta pra
        // esses registros, e só mexe no que realmente mudou.

        var diasParaRemover = treino.Dias
            .Where(d => novosDias.All(nd => nd.Letra != d.Letra))
            .ToList();

        foreach (var dia in diasParaRemover)
            treino.Dias.Remove(dia);

        foreach (var novoDia in novosDias)
        {
            var diaExistente = treino.Dias.FirstOrDefault(d => d.Letra == novoDia.Letra);

            if (diaExistente is null)
            {
                treino.Dias.Add(novoDia);
                continue;
            }

            diaExistente.FocoMuscular = novoDia.FocoMuscular;
            diaExistente.Ordem = novoDia.Ordem;

            var exerciciosParaRemover = diaExistente.Exercicios
                .Where(e => novoDia.Exercicios.All(ne => ne.ExercicioId != e.ExercicioId))
                .ToList();

            foreach (var exercicio in exerciciosParaRemover)
                diaExistente.Exercicios.Remove(exercicio);

            foreach (var novoExercicio in novoDia.Exercicios)
            {
                var exercicioExistente = diaExistente.Exercicios
                    .FirstOrDefault(e => e.ExercicioId == novoExercicio.ExercicioId);

                if (exercicioExistente is null)
                {
                    diaExistente.Exercicios.Add(novoExercicio);
                }
                else
                {
                    exercicioExistente.Series = novoExercicio.Series;
                    exercicioExistente.Repeticoes = novoExercicio.Repeticoes;
                    exercicioExistente.Ordem = novoExercicio.Ordem;
                }
            }
        }

        await db.SaveChangesAsync();
        return treino;
    }

    public async Task ExcluirAsync(int treinoId)
    {
        using var db = _dbContextFactory.CreateDbContext();

        var treino = await db.Treinos.FindAsync(treinoId);
        if (treino is not null)
        {
            db.Treinos.Remove(treino);
            await db.SaveChangesAsync();
        }
    }
}

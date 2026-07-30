using Microsoft.EntityFrameworkCore;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Data.Seed;

public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        ArgumentNullException.ThrowIfNull(db);

        await SeedExerciciosAsync(db);
        await SeedModelosTreinoAsync(db);
    }

    private static async Task SeedExerciciosAsync(AppDbContext db)
    {
        var seed = ExerciciosSeedData.Obter();
        ValidarExercicios(seed);

        var nomesExistentes = await db.Exercicios
            .AsNoTracking()
            .Select(e => e.Nome)
            .ToHashSetAsync();

        var novos = seed
            .Where(e => !nomesExistentes.Contains(e.Nome))
            .ToList();

        if (novos.Count == 0)
            return;

        db.Exercicios.AddRange(novos);
        await db.SaveChangesAsync();
    }

    private static async Task SeedModelosTreinoAsync(AppDbContext db)
    {
        var idsPorNome = await db.Exercicios
            .AsNoTracking()
            .ToDictionaryAsync(e => e.Nome, e => e.Id);

        var modelos = ModelosTreinoSeedData.Obter(idsPorNome);
        ValidarModelos(modelos);

        var nomesExistentes = await db.ModelosTreino
            .AsNoTracking()
            .Select(m => m.Nome)
            .ToHashSetAsync();

        var novos = modelos
            .Where(m => !nomesExistentes.Contains(m.Nome))
            .ToList();

        if (novos.Count == 0)
            return;

        db.ModelosTreino.AddRange(novos);
        await db.SaveChangesAsync();
    }

    private static void ValidarExercicios(IReadOnlyCollection<Exercicio> exercicios)
    {
        var duplicados = exercicios
            .GroupBy(e => e.Nome, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicados.Count > 0)
        {
            throw new InvalidOperationException(
                $"Existem exercícios duplicados no seed: {string.Join(", ", duplicados)}");
        }
    }

    private static void ValidarModelos(IReadOnlyCollection<ModeloTreino> modelos)
    {
        var duplicados = modelos
            .GroupBy(m => m.Nome, StringComparer.OrdinalIgnoreCase)
            .Where(g => g.Count() > 1)
            .Select(g => g.Key)
            .ToList();

        if (duplicados.Count > 0)
        {
            throw new InvalidOperationException(
                $"Existem modelos de treino duplicados no seed: {string.Join(", ", duplicados)}");
        }

        foreach (var modelo in modelos)
        {
            if (modelo.FrequenciaSemanal is < 1 or > 7)
            {
                throw new InvalidOperationException(
                    $"O modelo '{modelo.Nome}' possui frequência semanal inválida: {modelo.FrequenciaSemanal}.");
            }

            if (modelo.Dias is null || modelo.Dias.Count == 0 ||
                modelo.Dias.Count > modelo.FrequenciaSemanal ||
                modelo.FrequenciaSemanal % modelo.Dias.Count != 0)
            {
                throw new InvalidOperationException(
                    $"O modelo '{modelo.Nome}' possui {modelo.Dias?.Count ?? 0} dias para " +
                    $"uma frequência de {modelo.FrequenciaSemanal}x por semana. " +
                    "A quantidade de dias deve ser um divisor positivo da frequência semanal.");
            }
        }
    }
}

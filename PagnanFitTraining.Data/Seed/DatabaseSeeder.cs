using Microsoft.EntityFrameworkCore;

namespace PagnanFitTraining.Data.Seed;

/// <summary>
/// Orquestra o seed inicial do banco. Os dados em si (catálogo de exercícios e os
/// treinos prontos de cada categoria) ficam em arquivos separados nesta mesma pasta
/// — ExerciciosSeedData, ModelosMasculinoSeedData, ModelosFemininoSeedData e
/// ModelosIdososSeedData — para manter este arquivo pequeno e fácil de navegar.
/// </summary>
public static class DatabaseSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await SeedExerciciosAsync(db);
        await SeedModelosTreinoAsync(db);
    }

    private static async Task SeedExerciciosAsync(AppDbContext db)
    {
        if (await db.Exercicios.AnyAsync())
            return;

        db.Exercicios.AddRange(ExerciciosSeedData.Obter());
        await db.SaveChangesAsync();
    }

    private static async Task SeedModelosTreinoAsync(AppDbContext db)
    {
        if (await db.ModelosTreino.AnyAsync())
            return;

        var idsPorNome = await db.Exercicios.ToDictionaryAsync(e => e.Nome, e => e.Id);
        var modelos = ModelosTreinoSeedData.Obter(idsPorNome);

        db.ModelosTreino.AddRange(modelos);
        await db.SaveChangesAsync();
    }
}
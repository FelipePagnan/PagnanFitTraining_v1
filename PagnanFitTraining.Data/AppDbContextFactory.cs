using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PagnanFitTraining.Data;

/// <summary>
/// Usada apenas pelas ferramentas do EF Core (dotnet ef migrations, dotnet ef database update)
/// em tempo de design. O MauiProgram.CreateMauiApp() não pode ser chamado nesse momento porque
/// depende de APIs de runtime do MAUI (como FileSystem.AppDataDirectory) que só existem com o
/// app rodando de verdade em um dispositivo/emulador. Esta classe contorna isso fornecendo um
/// caminho de banco alternativo, usado só para gerar as migrations.
/// </summary>
public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<AppDbContext>();

        var dbPath = Path.Combine(AppContext.BaseDirectory, "pagnanfittraining_designtime.db3");
        optionsBuilder.UseSqlite($"Filename={dbPath}");

        return new AppDbContext(optionsBuilder.Options);
    }
}

using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PagnanFitTraining.Data;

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

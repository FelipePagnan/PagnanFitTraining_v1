using CommunityToolkit.Maui;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Data;
using PagnanFitTraining.Data.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace PagnanFitTraining.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        AppDomain.CurrentDomain.UnhandledException += (s, e) => LogCrash(e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (s, e) => LogCrash(e.Exception);

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("MaterialSymbols.ttf", "MaterialSymbols");
            });

        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pagnanfittraining.db3");

        builder.Services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite($"Filename={dbPath}"));

        builder.Services.AddSingleton<ITreinoRepository, TreinoRepository>();
        builder.Services.AddSingleton<IUsuarioRepository, UsuarioRepository>();
        builder.Services.AddSingleton<IExercicioRepository, ExercicioRepository>();
        builder.Services.AddSingleton<IModeloTreinoRepository, ModeloTreinoRepository>();
        builder.Services.AddSingleton<ISessaoTreinoRepository, SessaoTreinoRepository>();
        builder.Services.AddSingleton<ISessaoUsuarioService, Services.SessaoUsuarioService>();

        builder.Services.AddTransient<ViewModels.PerfilViewModel>();
        builder.Services.AddTransient<Views.PerfilPage>();
        builder.Services.AddTransient<ViewModels.HomeViewModel>();
        builder.Services.AddTransient<Views.HomePage>();
        builder.Services.AddTransient<ViewModels.ConfiguracoesViewModel>();
        builder.Services.AddTransient<Views.ConfiguracoesPage>();
        builder.Services.AddTransient<ViewModels.CronometroViewModel>();
        builder.Services.AddTransient<Views.CronometroPage>();
        builder.Services.AddTransient<ViewModels.ProgressaoViewModel>();
        builder.Services.AddTransient<Views.ProgressaoPage>();
        builder.Services.AddTransient<ViewModels.ProgressaoExercicioDetalheViewModel>();
        builder.Services.AddTransient<Views.ProgressaoExercicioDetalhePage>();
        builder.Services.AddTransient<ViewModels.EscolherModeloViewModel>();
        builder.Services.AddTransient<Views.EscolherModeloPage>();
        builder.Services.AddTransient<ViewModels.EscolherCategoriaViewModel>();
        builder.Services.AddTransient<Views.EscolherCategoriaPage>();
        builder.Services.AddTransient<ViewModels.EscolherCategoriaTodosViewModel>();
        builder.Services.AddTransient<Views.EscolherCategoriaTodosPage>();
        builder.Services.AddTransient<ViewModels.EscolherNivelViewModel>();
        builder.Services.AddTransient<Views.EscolherNivelPage>();
        builder.Services.AddTransient<ViewModels.EscolherObjetivoViewModel>();
        builder.Services.AddTransient<Views.EscolherObjetivoPage>();
        builder.Services.AddTransient<ViewModels.ModeloTreinoDetalheViewModel>();
        builder.Services.AddTransient<Views.ModeloTreinoDetalhePage>();
        builder.Services.AddTransient<ViewModels.MeusTreinosViewModel>();
        builder.Services.AddTransient<Views.MeusTreinosPage>();
        builder.Services.AddTransient<ViewModels.MeuTreinoDetalheViewModel>();
        builder.Services.AddTransient<Views.MeuTreinoDetalhePage>();
        builder.Services.AddTransient<ViewModels.CriarTreinoViewModel>();
        builder.Services.AddTransient<Views.CriarTreinoPage>();
        builder.Services.AddTransient<ViewModels.SelecionarExercicioViewModel>();
        builder.Services.AddTransient<Views.SelecionarExercicioPage>();
        builder.Services.AddTransient<ViewModels.ExecutarTreinoViewModel>();
        builder.Services.AddTransient<Views.ExecutarTreinoPage>();
        builder.Services.AddTransient<ViewModels.HistoricoTreinoViewModel>();
        builder.Services.AddTransient<Views.HistoricoTreinoPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

#if WINDOWS10_0_17763_0_OR_GREATER
        Microsoft.Maui.Handlers.LabelHandler.Mapper.AppendToMapping("PagnanUnpackagedFonts", (handler, view) =>
        {
            var familia = view.Font.Family;
            if (string.IsNullOrEmpty(familia))
                return;

            handler.PlatformView.FontFamily = familia switch
            {
                "MaterialSymbols" => new Microsoft.UI.Xaml.Media.FontFamily("MaterialSymbols.ttf#Material Symbols Outlined"),
                _ => handler.PlatformView.FontFamily
            };
        });
#endif

        var app = builder.Build();

        try
        {
            var dbFactory = app.Services.GetRequiredService<IDbContextFactory<AppDbContext>>();
            using var db = dbFactory.CreateDbContext();

            try
            {
                db.Database.Migrate();
            }
            catch
            {
                db.Database.EnsureDeleted();
                db.Database.Migrate();
            }

            PagnanFitTraining.Data.Seed.DatabaseSeeder.SeedAsync(db).GetAwaiter().GetResult();
        }
        catch (Exception ex)
        {
            LogCrash(ex);
            throw;
        }

        return app;
    }

    private static void LogCrash(Exception? ex)
    {
        try
        {
            var path = Path.Combine(FileSystem.AppDataDirectory, "crash_log.txt");
            File.AppendAllText(path, $"[{DateTime.Now}]{Environment.NewLine}{ex}{Environment.NewLine}{Environment.NewLine}");
        }
        catch
        {
        }
    }
}

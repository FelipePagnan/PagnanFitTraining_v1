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
        // Captura qualquer exceção não tratada e salva num arquivo de texto,
        // para conseguirmos diagnosticar crashes silenciosos (comum em apps GUI do Windows).
        AppDomain.CurrentDomain.UnhandledException += (s, e) => LogCrash(e.ExceptionObject as Exception);
        TaskScheduler.UnobservedTaskException += (s, e) => LogCrash(e.Exception);

        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .UseMauiCommunityToolkit()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
            });

        // Caminho do banco SQLite dentro da pasta de dados do app (funciona em Android/iOS/Windows/Mac)
        var dbPath = Path.Combine(FileSystem.AppDataDirectory, "pagnanfittraining.db3");

        // Usamos uma FÁBRICA de contextos (não uma única instância compartilhada) —
        // cada operação de banco cria e descarta seu próprio DbContext de vida curta.
        // Isso é o padrão recomendado pela própria Microsoft pra apps de vida longa
        // (desktop/mobile), e evita uma classe inteira de bugs de inconsistência que
        // teríamos com um único DbContext vivendo a sessão inteira (dados desatualizados
        // em memória, conflitos quando duas operações acontecem quase ao mesmo tempo, etc).
        builder.Services.AddDbContextFactory<AppDbContext>(options =>
            options.UseSqlite($"Filename={dbPath}"));

        // Repositórios
        builder.Services.AddSingleton<ITreinoRepository, TreinoRepository>();
        builder.Services.AddSingleton<IUsuarioRepository, UsuarioRepository>();
        builder.Services.AddSingleton<IExercicioRepository, ExercicioRepository>();
        builder.Services.AddSingleton<IModeloTreinoRepository, ModeloTreinoRepository>();
        builder.Services.AddSingleton<ISessaoTreinoRepository, SessaoTreinoRepository>();
        builder.Services.AddSingleton<ISessaoUsuarioService, Services.SessaoUsuarioService>();

        // ViewModels e Páginas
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

        var app = builder.Build();

        try
        {
            // Garante que o banco e as tabelas existam ao iniciar o app
            var dbFactory = app.Services.GetRequiredService<IDbContextFactory<AppDbContext>>();
            using var db = dbFactory.CreateDbContext();
            db.Database.Migrate();

            // Popula o catálogo de exercícios e os modelos de treino (ABC/ABCD/ABCDE)
            // na primeira execução — não faz nada se os dados já existirem.
            PagnanFitTraining.Data.Seed.DatabaseSeeder.SeedAsync(db).GetAwaiter().GetResult();

            // Log temporário de diagnóstico, só para confirmar que o seed populou o banco.
            var qtdExercicios = db.Exercicios.Count();
            var qtdModelos = db.ModelosTreino.Count();
            var debugPath = Path.Combine(FileSystem.AppDataDirectory, "seed_debug.txt");
            File.WriteAllText(debugPath, $"Exercícios: {qtdExercicios}{Environment.NewLine}Modelos de treino: {qtdModelos}{Environment.NewLine}");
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
            // Se nem isso funcionar, não há muito mais a fazer aqui.
        }
    }
}


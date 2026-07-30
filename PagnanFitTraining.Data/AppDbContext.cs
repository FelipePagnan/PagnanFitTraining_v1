using PagnanFitTraining.Core.Models;
using Microsoft.EntityFrameworkCore;

namespace PagnanFitTraining.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Exercicio> Exercicios => Set<Exercicio>();

    public DbSet<ModeloTreino> ModelosTreino => Set<ModeloTreino>();
    public DbSet<ModeloTreinoDia> ModelosTreinoDia => Set<ModeloTreinoDia>();
    public DbSet<ModeloTreinoExercicio> ModelosTreinoExercicio => Set<ModeloTreinoExercicio>();

    public DbSet<Treino> Treinos => Set<Treino>();
    public DbSet<TreinoDia> TreinosDia => Set<TreinoDia>();
    public DbSet<TreinoExercicio> TreinosExercicio => Set<TreinoExercicio>();

    public DbSet<SessaoTreino> SessoesTreino => Set<SessaoTreino>();
    public DbSet<SessaoExercicio> SessoesExercicio => Set<SessaoExercicio>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Usuario>()
            .HasMany(u => u.Treinos)
            .WithOne(t => t.Usuario)
            .HasForeignKey(t => t.UsuarioId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<Exercicio>()
            .HasOne<Usuario>()
            .WithMany()
            .HasForeignKey(e => e.UsuarioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<ModeloTreino>()
            .HasMany(m => m.Dias)
            .WithOne(d => d.ModeloTreino)
            .HasForeignKey(d => d.ModeloTreinoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ModeloTreinoDia>()
            .HasMany(d => d.Exercicios)
            .WithOne(e => e.ModeloTreinoDia)
            .HasForeignKey(e => e.ModeloTreinoDiaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<ModeloTreinoExercicio>()
            .HasOne(e => e.Exercicio)
            .WithMany()
            .HasForeignKey(e => e.ExercicioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Treino>()
            .HasMany(t => t.Dias)
            .WithOne(d => d.Treino)
            .HasForeignKey(d => d.TreinoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TreinoDia>()
            .HasMany(d => d.Exercicios)
            .WithOne(e => e.TreinoDia)
            .HasForeignKey(e => e.TreinoDiaId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<TreinoExercicio>()
            .HasOne(e => e.Exercicio)
            .WithMany()
            .HasForeignKey(e => e.ExercicioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SessaoTreino>()
            .HasMany(s => s.Exercicios)
            .WithOne(e => e.SessaoTreino)
            .HasForeignKey(e => e.SessaoTreinoId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<SessaoExercicio>()
            .HasOne(e => e.TreinoExercicio)
            .WithMany()
            .HasForeignKey(e => e.TreinoExercicioId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<SessaoTreino>()
            .HasOne(s => s.TreinoDia)
            .WithMany()
            .HasForeignKey(s => s.TreinoDiaId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}

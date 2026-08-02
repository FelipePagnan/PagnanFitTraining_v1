using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Core.Utils;
using PagnanFitTraining.Data;

namespace PagnanFitTraining.Tests.Helpers;

/// <summary>
/// Métodos auxiliares para popular o banco de testes com dados mínimos,
/// sem depender do seed completo (que traria 100+ exercícios e dezenas de modelos).
/// </summary>
public static class TestDataHelper
{
    public static async Task<Usuario> CriarUsuarioAsync(AppDbContext db, string nome = "Teste", string pin = "1234")
    {
        var usuario = new Usuario
        {
            Nome = nome,
            Genero = GeneroUsuario.Masculino,
            PinHash = PinHasher.Hash(pin)
        };
        db.Usuarios.Add(usuario);
        await db.SaveChangesAsync();
        return usuario;
    }

    public static async Task<List<Exercicio>> CriarExerciciosAsync(AppDbContext db)
    {
        var exercicios = new List<Exercicio>
        {
            new() { Nome = "Supino Reto", GrupoMuscular = "Peito" },
            new() { Nome = "Supino Inclinado", GrupoMuscular = "Peito" },
            new() { Nome = "Crossover", GrupoMuscular = "Peito" },
            new() { Nome = "Remada Curvada com Barra", GrupoMuscular = "Costas" },
            new() { Nome = "Puxada Frontal Aberta", GrupoMuscular = "Costas" },
            new() { Nome = "Agachamento Livre", GrupoMuscular = "Quadríceps" },
            new() { Nome = "Leg Press 45°", GrupoMuscular = "Quadríceps" },
            new() { Nome = "Rosca Direta", GrupoMuscular = "Bíceps" },
            new() { Nome = "Tríceps Pulley Corda", GrupoMuscular = "Tríceps" },
        };
        db.Exercicios.AddRange(exercicios);
        await db.SaveChangesAsync();
        return exercicios;
    }

    public static async Task<Treino> CriarTreinoCompletoAsync(AppDbContext db, int usuarioId, List<Exercicio> exercicios)
    {
        var treino = new Treino
        {
            UsuarioId = usuarioId,
            Nome = "ABC Teste",
            FrequenciaSemanal = 3,
            Dias = new List<TreinoDia>
            {
                new()
                {
                    Letra = "A", FocoMuscular = "Peito", Ordem = 0,
                    Exercicios = new List<TreinoExercicio>
                    {
                        new() { ExercicioId = exercicios[0].Id, Series = 4, Repeticoes = 10, Ordem = 0 },
                        new() { ExercicioId = exercicios[1].Id, Series = 3, Repeticoes = 12, Ordem = 1 },
                    }
                },
                new()
                {
                    Letra = "B", FocoMuscular = "Costas", Ordem = 1,
                    Exercicios = new List<TreinoExercicio>
                    {
                        new() { ExercicioId = exercicios[3].Id, Series = 4, Repeticoes = 10, Ordem = 0 },
                        new() { ExercicioId = exercicios[4].Id, Series = 3, Repeticoes = 12, Ordem = 1 },
                    }
                },
                new()
                {
                    Letra = "C", FocoMuscular = "Pernas", Ordem = 2,
                    Exercicios = new List<TreinoExercicio>
                    {
                        new() { ExercicioId = exercicios[5].Id, Series = 4, Repeticoes = 8, Ordem = 0 },
                    }
                }
            }
        };

        db.Treinos.Add(treino);
        await db.SaveChangesAsync();
        return treino;
    }

    public static async Task<ModeloTreino> CriarModeloTreinoAsync(AppDbContext db, List<Exercicio> exercicios)
    {
        var modelo = new ModeloTreino
        {
            Nome = "ABC Hipertrofia",
            FrequenciaSemanal = 3,
            Categoria = CategoriaTreino.Masculino,
            Nivel = NivelTreino.Iniciante,
            Objetivo = ObjetivoTreino.Hipertrofia,
            Dias = new List<ModeloTreinoDia>
            {
                new()
                {
                    Letra = "A", FocoMuscular = "Peito e Tríceps", Ordem = 0,
                    Exercicios = new List<ModeloTreinoExercicio>
                    {
                        new() { ExercicioId = exercicios[0].Id, Series = 4, Repeticoes = 10, Ordem = 0 },
                        new() { ExercicioId = exercicios[8].Id, Series = 3, Repeticoes = 12, Ordem = 1 },
                    }
                },
                new()
                {
                    Letra = "B", FocoMuscular = "Costas e Bíceps", Ordem = 1,
                    Exercicios = new List<ModeloTreinoExercicio>
                    {
                        new() { ExercicioId = exercicios[3].Id, Series = 4, Repeticoes = 10, Ordem = 0 },
                        new() { ExercicioId = exercicios[7].Id, Series = 3, Repeticoes = 12, Ordem = 1 },
                    }
                },
            }
        };

        db.ModelosTreino.Add(modelo);
        await db.SaveChangesAsync();
        return modelo;
    }
}

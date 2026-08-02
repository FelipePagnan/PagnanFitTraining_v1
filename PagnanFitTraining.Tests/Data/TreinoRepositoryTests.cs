using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Data.Repositories;
using PagnanFitTraining.Tests.Helpers;
using Xunit;

namespace PagnanFitTraining.Tests.Data;

public class TreinoRepositoryTests : IDisposable
{
    private readonly TestDbContextFactory _factory;
    private readonly TreinoRepository _repo;

    public TreinoRepositoryTests()
    {
        _factory = new TestDbContextFactory();
        _repo = new TreinoRepository(_factory);
    }

    public void Dispose() => _factory.Dispose();

    private async Task<(Usuario usuario, List<Exercicio> exercicios)> SeedBaseAsync()
    {
        using var db = _factory.CreateDbContext();
        var usuario = await TestDataHelper.CriarUsuarioAsync(db);
        var exercicios = await TestDataHelper.CriarExerciciosAsync(db);
        return (usuario, exercicios);
    }

    [Fact]
    public async Task SalvarAsync_NovoTreino_GeraId()
    {
        var (usuario, exercicios) = await SeedBaseAsync();

        var treino = new Treino
        {
            UsuarioId = usuario.Id,
            Nome = "Meu Treino",
            FrequenciaSemanal = 3,
            Dias = new List<TreinoDia>
            {
                new()
                {
                    Letra = "A", FocoMuscular = "Peito", Ordem = 0,
                    Exercicios = new List<TreinoExercicio>
                    {
                        new() { ExercicioId = exercicios[0].Id, Series = 4, Repeticoes = 10, Ordem = 0 }
                    }
                }
            }
        };

        var salvo = await _repo.SalvarAsync(treino);

        Assert.True(salvo.Id > 0);
    }

    [Fact]
    public async Task ListarPorUsuarioAsync_RetornaSoDoUsuario()
    {
        var (usuario, exercicios) = await SeedBaseAsync();
        using (var db = _factory.CreateDbContext())
            await TestDataHelper.CriarTreinoCompletoAsync(db, usuario.Id, exercicios);

        var treinos = await _repo.ListarPorUsuarioAsync(usuario.Id);

        Assert.Single(treinos);
        Assert.Equal("ABC Teste", treinos[0].Nome);
    }

    [Fact]
    public async Task ListarPorUsuarioAsync_FavoritosPrimeiro()
    {
        var (usuario, exercicios) = await SeedBaseAsync();

        using (var db = _factory.CreateDbContext())
        {
            db.Treinos.Add(new Treino
            {
                UsuarioId = usuario.Id, Nome = "Não favorito",
                FrequenciaSemanal = 2, EhFavorito = false
            });
            db.Treinos.Add(new Treino
            {
                UsuarioId = usuario.Id, Nome = "Favorito",
                FrequenciaSemanal = 3, EhFavorito = true
            });
            await db.SaveChangesAsync();
        }

        var treinos = await _repo.ListarPorUsuarioAsync(usuario.Id);

        Assert.Equal("Favorito", treinos[0].Nome);
    }

    [Fact]
    public async Task ObterPorIdComDetalhesAsync_CarregaDiasEExercicios()
    {
        var (usuario, exercicios) = await SeedBaseAsync();
        Treino treino;
        using (var db = _factory.CreateDbContext())
            treino = await TestDataHelper.CriarTreinoCompletoAsync(db, usuario.Id, exercicios);

        var resultado = await _repo.ObterPorIdComDetalhesAsync(treino.Id);

        Assert.NotNull(resultado);
        Assert.Equal(3, resultado.Dias.Count);
        Assert.True(resultado.Dias.All(d => d.Exercicios.Count > 0));
        Assert.NotNull(resultado.Dias[0].Exercicios[0].Exercicio);
    }

    [Fact]
    public async Task ObterPorIdComDetalhesAsync_IdInexistente_RetornaNull()
    {
        var resultado = await _repo.ObterPorIdComDetalhesAsync(999);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task AlternarFavoritoAsync_InverteValor()
    {
        var (usuario, exercicios) = await SeedBaseAsync();
        Treino treino;
        using (var db = _factory.CreateDbContext())
            treino = await TestDataHelper.CriarTreinoCompletoAsync(db, usuario.Id, exercicios);

        // Começa false
        await _repo.AlternarFavoritoAsync(treino.Id);

        var resultado = await _repo.ObterPorIdComDetalhesAsync(treino.Id);
        Assert.True(resultado!.EhFavorito);

        // Inverte de volta
        await _repo.AlternarFavoritoAsync(treino.Id);

        resultado = await _repo.ObterPorIdComDetalhesAsync(treino.Id);
        Assert.False(resultado!.EhFavorito);
    }

    [Fact]
    public async Task ExcluirAsync_RemoveTreino()
    {
        var (usuario, exercicios) = await SeedBaseAsync();
        Treino treino;
        using (var db = _factory.CreateDbContext())
            treino = await TestDataHelper.CriarTreinoCompletoAsync(db, usuario.Id, exercicios);

        await _repo.ExcluirAsync(treino.Id);

        var resultado = await _repo.ObterPorIdComDetalhesAsync(treino.Id);
        Assert.Null(resultado);
    }

    [Fact]
    public async Task ExcluirAsync_IdInexistente_NaoLancaExcecao()
    {
        await _repo.ExcluirAsync(999);
    }

    [Fact]
    public async Task AtualizarComDiasAsync_AtualizaNomeEFrequencia()
    {
        var (usuario, exercicios) = await SeedBaseAsync();
        Treino treino;
        using (var db = _factory.CreateDbContext())
            treino = await TestDataHelper.CriarTreinoCompletoAsync(db, usuario.Id, exercicios);

        var novosDias = new List<TreinoDia>
        {
            new()
            {
                Letra = "A", FocoMuscular = "Peito Atualizado", Ordem = 0,
                Exercicios = new List<TreinoExercicio>
                {
                    new() { ExercicioId = exercicios[0].Id, Series = 5, Repeticoes = 8, Ordem = 0 }
                }
            }
        };

        var atualizado = await _repo.AtualizarComDiasAsync(treino.Id, "Novo Nome", 1, novosDias);

        Assert.NotNull(atualizado);
        Assert.Equal("Novo Nome", atualizado.Nome);
        Assert.Equal(1, atualizado.FrequenciaSemanal);
    }

    [Fact]
    public async Task AtualizarComDiasAsync_RemoveDiasExtras()
    {
        var (usuario, exercicios) = await SeedBaseAsync();
        Treino treino;
        using (var db = _factory.CreateDbContext())
            treino = await TestDataHelper.CriarTreinoCompletoAsync(db, usuario.Id, exercicios);

        // Atualiza para ter só 1 dia (antes tinha 3)
        var novosDias = new List<TreinoDia>
        {
            new()
            {
                Letra = "A", FocoMuscular = "Peito", Ordem = 0,
                Exercicios = new List<TreinoExercicio>
                {
                    new() { ExercicioId = exercicios[0].Id, Series = 4, Repeticoes = 10, Ordem = 0 }
                }
            }
        };

        await _repo.AtualizarComDiasAsync(treino.Id, treino.Nome, 1, novosDias);

        var resultado = await _repo.ObterPorIdComDetalhesAsync(treino.Id);
        Assert.Single(resultado!.Dias);
    }

    [Fact]
    public async Task AtualizarComDiasAsync_IdInexistente_RetornaNull()
    {
        var resultado = await _repo.AtualizarComDiasAsync(999, "X", 1, new List<TreinoDia>());

        Assert.Null(resultado);
    }
}

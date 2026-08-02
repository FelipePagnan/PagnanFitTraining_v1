using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Core.Utils;
using PagnanFitTraining.Data.Repositories;
using PagnanFitTraining.Tests.Helpers;
using Xunit;

namespace PagnanFitTraining.Tests.Data;

public class UsuarioRepositoryTests : IDisposable
{
    private readonly TestDbContextFactory _factory;
    private readonly UsuarioRepository _repo;

    public UsuarioRepositoryTests()
    {
        _factory = new TestDbContextFactory();
        _repo = new UsuarioRepository(_factory);
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task CriarAsync_SalvaUsuarioNoBanco()
    {
        var usuario = new Usuario { Nome = "João", PinHash = PinHasher.Hash("1234") };

        var criado = await _repo.CriarAsync(usuario);

        Assert.True(criado.Id > 0);
        Assert.Equal("João", criado.Nome);
    }

    [Fact]
    public async Task ListarTodosAsync_RetornaUsuarios()
    {
        using (var db = _factory.CreateDbContext())
            await TestDataHelper.CriarUsuarioAsync(db, "Maria");

        var todos = await _repo.ListarTodosAsync();

        Assert.Single(todos);
        Assert.Equal("Maria", todos[0].Nome);
    }

    [Fact]
    public async Task ObterPorIdAsync_UsuarioExistente_Retorna()
    {
        Usuario criado;
        using (var db = _factory.CreateDbContext())
            criado = await TestDataHelper.CriarUsuarioAsync(db, "Carlos");

        var resultado = await _repo.ObterPorIdAsync(criado.Id);

        Assert.NotNull(resultado);
        Assert.Equal("Carlos", resultado.Nome);
    }

    [Fact]
    public async Task ObterPorIdAsync_UsuarioInexistente_RetornaNull()
    {
        var resultado = await _repo.ObterPorIdAsync(999);

        Assert.Null(resultado);
    }

    [Fact]
    public async Task AtualizarAsync_AlteraDados()
    {
        Usuario criado;
        using (var db = _factory.CreateDbContext())
            criado = await TestDataHelper.CriarUsuarioAsync(db, "Antes");

        criado.Nome = "Depois";
        await _repo.AtualizarAsync(criado);

        var atualizado = await _repo.ObterPorIdAsync(criado.Id);
        Assert.Equal("Depois", atualizado!.Nome);
    }

    [Fact]
    public async Task ExcluirAsync_RemoveUsuario()
    {
        Usuario criado;
        using (var db = _factory.CreateDbContext())
            criado = await TestDataHelper.CriarUsuarioAsync(db, "Descartável");

        await _repo.ExcluirAsync(criado.Id);

        var resultado = await _repo.ObterPorIdAsync(criado.Id);
        Assert.Null(resultado);
    }

    [Fact]
    public async Task ExcluirAsync_UsuarioInexistente_NaoLancaExcecao()
    {
        await _repo.ExcluirAsync(999); // não deve lançar
    }

    [Fact]
    public async Task CriarAsync_AlemDoLimite_LancaExcecao()
    {
        using (var db = _factory.CreateDbContext())
        {
            for (int i = 0; i < Usuario.LimitePerfis; i++)
                await TestDataHelper.CriarUsuarioAsync(db, $"User{i}", $"{i:D4}");
        }

        var sextoUsuario = new Usuario { Nome = "Excedente", PinHash = PinHasher.Hash("9999") };

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _repo.CriarAsync(sextoUsuario));
    }

    [Fact]
    public async Task ExcluirAsync_ComTreinos_ExcluiEmCascata()
    {
        Usuario usuario;
        using (var db = _factory.CreateDbContext())
        {
            usuario = await TestDataHelper.CriarUsuarioAsync(db);
            var exercicios = await TestDataHelper.CriarExerciciosAsync(db);
            await TestDataHelper.CriarTreinoCompletoAsync(db, usuario.Id, exercicios);
        }

        await _repo.ExcluirAsync(usuario.Id);

        var resultado = await _repo.ObterPorIdAsync(usuario.Id);
        Assert.Null(resultado);
    }
}

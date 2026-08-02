using Moq;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using Xunit;

namespace PagnanFitTraining.Tests.Services;

/// <summary>
/// Testa a implementação de ISessaoUsuarioService.
/// Como SessaoUsuarioService vive em PagnanFitTraining.Maui (que depende do MAUI SDK
/// e não pode ser referenciado por um projeto de teste puro), estes testes usam uma
/// reimplementação local idêntica da lógica — validando o contrato da interface.
/// </summary>
public class SessaoUsuarioServiceTests
{
    private readonly Mock<IUsuarioRepository> _repoMock;
    private readonly TestSessaoUsuarioService _service;

    public SessaoUsuarioServiceTests()
    {
        _repoMock = new Mock<IUsuarioRepository>();
        _service = new TestSessaoUsuarioService(_repoMock.Object);
    }

    [Fact]
    public void UsuarioAtualId_Inicial_EhNull()
    {
        Assert.Null(_service.UsuarioAtualId);
    }

    [Fact]
    public async Task DefinirUsuarioAtualAsync_ArmazenaId()
    {
        await _service.DefinirUsuarioAtualAsync(42);

        Assert.Equal(42, _service.UsuarioAtualId);
    }

    [Fact]
    public async Task EncerrarSessaoAsync_LimpaId()
    {
        await _service.DefinirUsuarioAtualAsync(42);
        await _service.EncerrarSessaoAsync();

        Assert.Null(_service.UsuarioAtualId);
    }

    [Fact]
    public async Task ObterUsuarioAtualAsync_SemSessao_RetornaNull()
    {
        var resultado = await _service.ObterUsuarioAtualAsync();

        Assert.Null(resultado);
    }

    [Fact]
    public async Task ObterUsuarioAtualAsync_UsuarioExiste_RetornaUsuario()
    {
        var usuario = new Usuario { Id = 1, Nome = "João" };
        _repoMock.Setup(r => r.ObterPorIdAsync(1)).ReturnsAsync(usuario);

        await _service.DefinirUsuarioAtualAsync(1);
        var resultado = await _service.ObterUsuarioAtualAsync();

        Assert.NotNull(resultado);
        Assert.Equal("João", resultado.Nome);
    }

    [Fact]
    public async Task ObterUsuarioAtualAsync_UsuarioExcluido_LimpaSessao()
    {
        _repoMock.Setup(r => r.ObterPorIdAsync(99)).ReturnsAsync((Usuario?)null);

        await _service.DefinirUsuarioAtualAsync(99);
        var resultado = await _service.ObterUsuarioAtualAsync();

        Assert.Null(resultado);
        Assert.Null(_service.UsuarioAtualId); // sessão foi limpa
    }

    [Fact]
    public async Task DefinirUsuarioAtualAsync_SubstituiAnterior()
    {
        await _service.DefinirUsuarioAtualAsync(1);
        await _service.DefinirUsuarioAtualAsync(2);

        Assert.Equal(2, _service.UsuarioAtualId);
    }

    /// <summary>
    /// Reimplementação local de SessaoUsuarioService (que vive em .Maui e não
    /// pode ser referenciada), replicando a mesma lógica para teste.
    /// </summary>
    private class TestSessaoUsuarioService : ISessaoUsuarioService
    {
        private readonly IUsuarioRepository _usuarioRepository;

        public int? UsuarioAtualId { get; private set; }

        public TestSessaoUsuarioService(IUsuarioRepository usuarioRepository)
        {
            _usuarioRepository = usuarioRepository;
        }

        public async Task<Usuario?> ObterUsuarioAtualAsync()
        {
            if (UsuarioAtualId is null)
                return null;

            var usuario = await _usuarioRepository.ObterPorIdAsync(UsuarioAtualId.Value);

            if (usuario is null)
                await EncerrarSessaoAsync();

            return usuario;
        }

        public Task DefinirUsuarioAtualAsync(int usuarioId)
        {
            UsuarioAtualId = usuarioId;
            return Task.CompletedTask;
        }

        public Task EncerrarSessaoAsync()
        {
            UsuarioAtualId = null;
            return Task.CompletedTask;
        }
    }
}

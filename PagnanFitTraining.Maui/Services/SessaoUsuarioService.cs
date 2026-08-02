using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.Services;

public class SessaoUsuarioService : ISessaoUsuarioService
{
    private readonly IUsuarioRepository _usuarioRepository;

    public int? UsuarioAtualId { get; private set; }

    public SessaoUsuarioService(IUsuarioRepository usuarioRepository)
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

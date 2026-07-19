using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.Services;

/// <summary>
/// Implementação de <see cref="ISessaoUsuarioService"/>. A sessão fica só em
/// memória (dura enquanto o app está aberto, registrado como singleton no DI)
/// — de propósito NÃO persiste em disco entre uma abertura do app e outra,
/// pra sempre pedir login (PIN) quando o app é iniciado de novo. Trocar de
/// página dentro da mesma sessão continua sem pedir PIN de novo.
/// </summary>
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

        // Se o perfil foi excluído em outro lugar, limpa a sessão pra não travar
        // o app tentando usar um usuário que não existe mais.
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

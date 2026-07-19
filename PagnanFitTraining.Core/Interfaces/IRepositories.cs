using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Core.Interfaces;

public interface IUsuarioRepository
{
    Task<List<Usuario>> ListarTodosAsync();
    Task<Usuario?> ObterPorIdAsync(int id);
    Task<Usuario> CriarAsync(Usuario usuario);
    Task AtualizarAsync(Usuario usuario);
    Task ExcluirAsync(int id);
}

/// <summary>
/// Controla qual perfil (Usuario) está ativo no dispositivo agora, permitindo
/// até <see cref="Usuario.LimitePerfis"/> perfis diferentes no mesmo app.
/// A sessão é persistida em disco, então o último perfil ativo continua
/// logado mesmo depois de fechar e abrir o app de novo.
/// </summary>
public interface ISessaoUsuarioService
{
    /// <summary>Id do perfil ativo agora, ou null se ninguém estiver logado.</summary>
    int? UsuarioAtualId { get; }

    Task<Usuario?> ObterUsuarioAtualAsync();
    Task DefinirUsuarioAtualAsync(int usuarioId);

    /// <summary>Encerra a sessão (logoff), sem apagar nenhum perfil.</summary>
    Task EncerrarSessaoAsync();
}

public interface IExercicioRepository
{
    Task<List<Exercicio>> ListarTodosAsync();
    Task<List<Exercicio>> BuscarPorNomeOuGrupoAsync(string termo);
}

public interface IModeloTreinoRepository
{
    Task<List<ModeloTreino>> ListarTodosAsync();
    Task<List<ModeloTreino>> ListarPorFiltroAsync(CategoriaTreino categoria, NivelTreino nivel, ObjetivoTreino? objetivo);
    Task<List<ModeloTreino>> ListarPorCategoriaAsync(CategoriaTreino categoria);
    Task<ModeloTreino?> ObterPorIdComDetalhesAsync(int id);
}

public interface ITreinoRepository
{
    Task<List<Treino>> ListarPorUsuarioAsync(int usuarioId);
    Task<Treino?> ObterPorIdComDetalhesAsync(int treinoId);
    Task<Treino> SalvarAsync(Treino treino);
    Task<Treino?> AtualizarComDiasAsync(int treinoId, string nome, int frequenciaSemanal, List<TreinoDia> novosDias);
    Task AlternarFavoritoAsync(int treinoId);
    Task ExcluirAsync(int treinoId);
}

public interface ISessaoTreinoRepository
{
    /// <summary>
    /// Retoma a sessão de hoje para esse dia de treino, se já existir e ainda não
    /// estiver completa; senão cria uma nova sessão com um item por exercício.
    /// </summary>
    Task<SessaoTreino> IniciarOuRetomarSessaoAsync(int treinoDiaId);

    Task<SessaoTreino?> ObterComDetalhesAsync(int sessaoTreinoId);

    Task<int> AtualizarExercicioAsync(int sessaoExercicioId, bool concluido, decimal? carga, int? repeticoes);

    Task<List<SessaoTreino>> ListarHistoricoPorTreinoAsync(int treinoId);

    /// <summary>Exercícios que o usuário já registrou carga alguma vez (pra tela de Progressão).</summary>
    Task<List<Exercicio>> ListarExerciciosComHistoricoAsync(int usuarioId);

    /// <summary>Evolução de carga/repetições de um exercício específico, em ordem cronológica.</summary>
    Task<List<PontoProgressao>> ObterProgressaoAsync(int usuarioId, int exercicioId);

    /// <summary>Maior carga já registrada (concluída) pelo usuário nesse exercício, ou null se nunca registrou.</summary>
    Task<decimal?> ObterRecordeCargaAsync(int usuarioId, int exercicioId);
}

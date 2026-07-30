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
public interface ISessaoUsuarioService
{
    int? UsuarioAtualId { get; }

    Task<Usuario?> ObterUsuarioAtualAsync();
    Task DefinirUsuarioAtualAsync(int usuarioId);

    Task EncerrarSessaoAsync();
}

public interface IExercicioRepository
{
    Task<List<Exercicio>> ListarTodosAsync();

    Task<List<Exercicio>> ListarParaUsuarioAsync(int usuarioId);

    Task<List<Exercicio>> BuscarPorNomeOuGrupoAsync(string termo);

    Task<Exercicio> CriarPersonalizadoAsync(string nome, string grupoMuscular, int usuarioId);
    Task<Exercicio?> AtualizarPersonalizadoAsync(int exercicioId, string nome, string grupoMuscular, int usuarioId);
    Task<bool> EstaEmUsoAsync(int exercicioId);
    Task<bool> ExcluirPersonalizadoAsync(int exercicioId, int usuarioId);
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
    Task<SessaoTreino> IniciarOuRetomarSessaoAsync(int treinoDiaId);

    Task<SessaoTreino?> ObterComDetalhesAsync(int sessaoTreinoId);

    Task<int> AtualizarExercicioAsync(int sessaoExercicioId, bool concluido, decimal? carga, int? repeticoes);

    Task<List<SessaoTreino>> ListarHistoricoPorTreinoAsync(int treinoId);

    Task<List<Exercicio>> ListarExerciciosComHistoricoAsync(int usuarioId);

    Task<List<PontoProgressao>> ObterProgressaoAsync(int usuarioId, int exercicioId);

    Task<decimal?> ObterRecordeCargaAsync(int usuarioId, int exercicioId);
}

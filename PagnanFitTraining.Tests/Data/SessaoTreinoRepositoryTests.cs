using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Data.Repositories;
using PagnanFitTraining.Tests.Helpers;
using Xunit;

namespace PagnanFitTraining.Tests.Data;

public class SessaoTreinoRepositoryTests : IDisposable
{
    private readonly TestDbContextFactory _factory;
    private readonly SessaoTreinoRepository _repo;

    public SessaoTreinoRepositoryTests()
    {
        _factory = new TestDbContextFactory();
        _repo = new SessaoTreinoRepository(_factory);
    }

    public void Dispose() => _factory.Dispose();

    private async Task<(Usuario usuario, List<Exercicio> exercicios, Treino treino)> SeedCompletoAsync()
    {
        using var db = _factory.CreateDbContext();
        var usuario = await TestDataHelper.CriarUsuarioAsync(db);
        var exercicios = await TestDataHelper.CriarExerciciosAsync(db);
        var treino = await TestDataHelper.CriarTreinoCompletoAsync(db, usuario.Id, exercicios);
        return (usuario, exercicios, treino);
    }

    #region IniciarOuRetomarSessaoAsync

    [Fact]
    public async Task IniciarOuRetomarSessaoAsync_CriaNovaSessao()
    {
        var (_, _, treino) = await SeedCompletoAsync();
        var diaId = treino.Dias[0].Id;

        var sessao = await _repo.IniciarOuRetomarSessaoAsync(diaId);

        Assert.True(sessao.Id > 0);
        Assert.Equal(diaId, sessao.TreinoDiaId);
        Assert.NotEmpty(sessao.Exercicios);
    }

    [Fact]
    public async Task IniciarOuRetomarSessaoAsync_CriaExerciciosParaCadaTreinoExercicio()
    {
        var (_, _, treino) = await SeedCompletoAsync();
        var dia = treino.Dias[0]; // tem 2 exercícios

        var sessao = await _repo.IniciarOuRetomarSessaoAsync(dia.Id);

        Assert.Equal(dia.Exercicios.Count, sessao.Exercicios.Count);
    }

    [Fact]
    public async Task IniciarOuRetomarSessaoAsync_ExerciciosComeçamNaoConcluidos()
    {
        var (_, _, treino) = await SeedCompletoAsync();
        var diaId = treino.Dias[0].Id;

        var sessao = await _repo.IniciarOuRetomarSessaoAsync(diaId);

        Assert.All(sessao.Exercicios, e => Assert.False(e.Concluido));
    }

    [Fact]
    public async Task IniciarOuRetomarSessaoAsync_RetomaSessaoExistente()
    {
        var (_, _, treino) = await SeedCompletoAsync();
        var diaId = treino.Dias[0].Id;

        var sessao1 = await _repo.IniciarOuRetomarSessaoAsync(diaId);
        var sessao2 = await _repo.IniciarOuRetomarSessaoAsync(diaId);

        // Mesma sessão retomada (mesmo dia, exercícios incompletos)
        Assert.Equal(sessao1.Id, sessao2.Id);
    }

    [Fact]
    public async Task IniciarOuRetomarSessaoAsync_DiaInexistente_LancaExcecao()
    {
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => _repo.IniciarOuRetomarSessaoAsync(999));
    }

    #endregion

    #region ObterComDetalhesAsync

    [Fact]
    public async Task ObterComDetalhesAsync_CarregaTudo()
    {
        var (_, _, treino) = await SeedCompletoAsync();
        var sessao = await _repo.IniciarOuRetomarSessaoAsync(treino.Dias[0].Id);

        var resultado = await _repo.ObterComDetalhesAsync(sessao.Id);

        Assert.NotNull(resultado);
        Assert.NotNull(resultado.TreinoDia);
        Assert.NotEmpty(resultado.Exercicios);
        Assert.NotNull(resultado.Exercicios[0].TreinoExercicio);
        Assert.NotNull(resultado.Exercicios[0].TreinoExercicio.Exercicio);
    }

    [Fact]
    public async Task ObterComDetalhesAsync_IdInexistente_RetornaNull()
    {
        var resultado = await _repo.ObterComDetalhesAsync(999);

        Assert.Null(resultado);
    }

    #endregion

    #region AtualizarExercicioAsync

    [Fact]
    public async Task AtualizarExercicioAsync_SalvaCargaEConcluido()
    {
        var (_, _, treino) = await SeedCompletoAsync();
        var sessao = await _repo.IniciarOuRetomarSessaoAsync(treino.Dias[0].Id);
        var sessaoExercicioId = sessao.Exercicios[0].Id;

        var linhas = await _repo.AtualizarExercicioAsync(sessaoExercicioId, true, 50m, 10);

        Assert.Equal(1, linhas);

        // Verifica se gravou
        var sessaoAtualizada = await _repo.ObterComDetalhesAsync(sessao.Id);
        var exercicio = sessaoAtualizada!.Exercicios.First(e => e.Id == sessaoExercicioId);
        Assert.True(exercicio.Concluido);
        Assert.Equal(50m, exercicio.CargaUtilizada);
        Assert.Equal(10, exercicio.RepeticoesRealizadas);
    }

    [Fact]
    public async Task AtualizarExercicioAsync_CargaNula_SalvaNulo()
    {
        var (_, _, treino) = await SeedCompletoAsync();
        var sessao = await _repo.IniciarOuRetomarSessaoAsync(treino.Dias[0].Id);
        var sessaoExercicioId = sessao.Exercicios[0].Id;

        await _repo.AtualizarExercicioAsync(sessaoExercicioId, false, null, null);

        var sessaoAtualizada = await _repo.ObterComDetalhesAsync(sessao.Id);
        var exercicio = sessaoAtualizada!.Exercicios.First(e => e.Id == sessaoExercicioId);
        Assert.Null(exercicio.CargaUtilizada);
        Assert.Null(exercicio.RepeticoesRealizadas);
    }

    #endregion

    #region ListarHistoricoPorTreinoAsync

    [Fact]
    public async Task ListarHistoricoPorTreinoAsync_RetornaSessoesDaqueletreino()
    {
        var (_, _, treino) = await SeedCompletoAsync();
        await _repo.IniciarOuRetomarSessaoAsync(treino.Dias[0].Id);

        var historico = await _repo.ListarHistoricoPorTreinoAsync(treino.Id);

        Assert.Single(historico);
    }

    [Fact]
    public async Task ListarHistoricoPorTreinoAsync_SemSessoes_RetornaVazio()
    {
        var (_, _, treino) = await SeedCompletoAsync();

        var historico = await _repo.ListarHistoricoPorTreinoAsync(treino.Id);

        Assert.Empty(historico);
    }

    #endregion

    #region ListarExerciciosComHistoricoAsync

    [Fact]
    public async Task ListarExerciciosComHistoricoAsync_SemHistorico_RetornaVazio()
    {
        var (usuario, _, _) = await SeedCompletoAsync();

        var exercicios = await _repo.ListarExerciciosComHistoricoAsync(usuario.Id);

        Assert.Empty(exercicios);
    }

    [Fact]
    public async Task ListarExerciciosComHistoricoAsync_ComCarga_RetornaExercicio()
    {
        var (usuario, _, treino) = await SeedCompletoAsync();
        var sessao = await _repo.IniciarOuRetomarSessaoAsync(treino.Dias[0].Id);
        await _repo.AtualizarExercicioAsync(sessao.Exercicios[0].Id, true, 40m, 10);

        var exercicios = await _repo.ListarExerciciosComHistoricoAsync(usuario.Id);

        Assert.Single(exercicios);
    }

    #endregion

    #region ObterProgressaoAsync

    [Fact]
    public async Task ObterProgressaoAsync_RetornaPontosEmOrdemCronologica()
    {
        var (usuario, exercicios, treino) = await SeedCompletoAsync();

        // Sessão 1
        var sessao1 = await _repo.IniciarOuRetomarSessaoAsync(treino.Dias[0].Id);
        await _repo.AtualizarExercicioAsync(sessao1.Exercicios[0].Id, true, 30m, 10);

        // Marca todos como concluídos para poder criar nova sessão
        foreach (var ex in sessao1.Exercicios)
            await _repo.AtualizarExercicioAsync(ex.Id, true, 30m, 10);

        // Sessão 2 (nova, pois todos foram concluídos)
        var sessao2 = await _repo.IniciarOuRetomarSessaoAsync(treino.Dias[0].Id);
        await _repo.AtualizarExercicioAsync(sessao2.Exercicios[0].Id, true, 35m, 10);

        // Busca pelo exercicioId do primeiro exercício do dia A
        var exercicioId = treino.Dias[0].Exercicios[0].ExercicioId;
        var pontos = await _repo.ObterProgressaoAsync(usuario.Id, exercicioId);

        Assert.True(pontos.Count >= 1);
        // Verifica ordem cronológica
        for (int i = 1; i < pontos.Count; i++)
            Assert.True(pontos[i].Data >= pontos[i - 1].Data);
    }

    #endregion

    #region ObterRecordeCargaAsync

    [Fact]
    public async Task ObterRecordeCargaAsync_RetornaMaiorCarga()
    {
        var (usuario, _, treino) = await SeedCompletoAsync();
        var sessao = await _repo.IniciarOuRetomarSessaoAsync(treino.Dias[0].Id);

        // Marca o primeiro com 50kg
        await _repo.AtualizarExercicioAsync(sessao.Exercicios[0].Id, true, 50m, 10);

        var exercicioId = treino.Dias[0].Exercicios[0].ExercicioId;
        var recorde = await _repo.ObterRecordeCargaAsync(usuario.Id, exercicioId);

        Assert.Equal(50m, recorde);
    }

    [Fact]
    public async Task ObterRecordeCargaAsync_SemHistorico_RetornaNull()
    {
        var (usuario, _, _) = await SeedCompletoAsync();

        var recorde = await _repo.ObterRecordeCargaAsync(usuario.Id, 999);

        Assert.Null(recorde);
    }

    #endregion
}

using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.Messages;

/// <summary>
/// Enviada quando o usuário escolhe um exercício na tela de seleção,
/// para avisar a tela de "Criar treino" qual dia (identificado pela letra) deve recebê-lo.
/// </summary>
public sealed record ExercicioSelecionadoMessage(string Letra, Exercicio Exercicio);

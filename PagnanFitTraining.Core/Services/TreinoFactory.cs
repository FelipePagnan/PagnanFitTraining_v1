using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Core.Services;

/// <summary>
/// Responsável por transformar um ModeloTreino (template fixo, seed) em um Treino
/// pertencente a um usuário — para que ele possa editar sem afetar o modelo original.
/// </summary>
public static class TreinoFactory
{
    public static Treino CriarAPartirDeModelo(ModeloTreino modelo, int usuarioId)
    {
        var treino = new Treino
        {
            UsuarioId = usuarioId,
            Nome = modelo.Nome,
            FrequenciaSemanal = modelo.FrequenciaSemanal,
            ModeloTreinoOrigemId = modelo.Id,
            CriadoEm = DateTime.UtcNow
        };

        foreach (var diaModelo in modelo.Dias.OrderBy(d => d.Ordem))
        {
            var dia = new TreinoDia
            {
                Letra = diaModelo.Letra,
                FocoMuscular = diaModelo.FocoMuscular,
                Ordem = diaModelo.Ordem
            };

            foreach (var exModelo in diaModelo.Exercicios.OrderBy(e => e.Ordem))
            {
                dia.Exercicios.Add(new TreinoExercicio
                {
                    ExercicioId = exModelo.ExercicioId,
                    Series = exModelo.Series,
                    Repeticoes = exModelo.Repeticoes,
                    Ordem = exModelo.Ordem
                });
            }

            treino.Dias.Add(dia);
        }

        return treino;
    }

    /// <summary>
    /// Cria uma cópia independente de um treino já existente do usuário — útil pra
    /// usar como base de uma variação sem alterar o original. A cópia recebe um
    /// novo Id (é uma inserção nova) e não herda o status de favorito.
    /// </summary>
    public static Treino Duplicar(Treino original)
    {
        var copia = new Treino
        {
            UsuarioId = original.UsuarioId,
            Nome = $"{original.Nome} (cópia)",
            FrequenciaSemanal = original.FrequenciaSemanal,
            ModeloTreinoOrigemId = original.ModeloTreinoOrigemId,
            EhFavorito = false,
            CriadoEm = DateTime.UtcNow
        };

        foreach (var diaOriginal in original.Dias.OrderBy(d => d.Ordem))
        {
            var dia = new TreinoDia
            {
                Letra = diaOriginal.Letra,
                FocoMuscular = diaOriginal.FocoMuscular,
                Ordem = diaOriginal.Ordem
            };

            foreach (var exOriginal in diaOriginal.Exercicios.OrderBy(e => e.Ordem))
            {
                dia.Exercicios.Add(new TreinoExercicio
                {
                    ExercicioId = exOriginal.ExercicioId,
                    Series = exOriginal.Series,
                    Repeticoes = exOriginal.Repeticoes,
                    Ordem = exOriginal.Ordem
                });
            }

            copia.Dias.Add(dia);
        }

        return copia;
    }

    /// <summary>
    /// Sugere a divisão de letras (A, B, C...) a partir da frequência semanal
    /// escolhida no fluxo "Criar treino".
    /// </summary>
    public static List<string> SugerirLetrasPorFrequencia(int frequenciaSemanal)
    {
        var letras = new List<string>();
        for (int i = 0; i < frequenciaSemanal && i < 7; i++)
            letras.Add(((char)('A' + i)).ToString());

        return letras;
    }
}

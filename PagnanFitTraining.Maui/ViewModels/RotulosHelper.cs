using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

/// <summary>Traduz os valores de enum (vindos da rota) para textos amigáveis com ícone.</summary>
public static class RotulosHelper
{
    public static string Categoria(string valor) => valor switch
    {
        nameof(CategoriaTreino.Masculino) => "🚹 Masculino",
        nameof(CategoriaTreino.Feminino) => "🚺 Feminino",
        nameof(CategoriaTreino.EspecialIdosos) => "🧓 Treinos Especiais",
        _ => valor
    };

    public static string Nivel(string valor) => valor switch
    {
        nameof(NivelTreino.Iniciante) => "🌱 Iniciante",
        nameof(NivelTreino.Intermediario) => "⚙️ Intermediário",
        nameof(NivelTreino.Avancado) => "🔥 Avançado",
        _ => valor
    };

    public static string Objetivo(string valor) => valor switch
    {
        nameof(ObjetivoTreino.Hipertrofia) => "💪 Hipertrofia",
        nameof(ObjetivoTreino.Forca) => "🏋️ Força",
        nameof(ObjetivoTreino.ResistenciaMuscular) => "🔁 Resistência Muscular",
        nameof(ObjetivoTreino.Emagrecimento) => "⚡ Emagrecimento",
        _ => valor
    };
}

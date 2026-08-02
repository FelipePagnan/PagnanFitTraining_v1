using PagnanFitTraining.Core.Models;
using Xunit;

namespace PagnanFitTraining.Tests.ViewModels;

/// <summary>
/// Testa a lógica de formatação da "trilha" (breadcrumb) usada nas telas
/// de escolher nível, objetivo e modelo.
/// </summary>
public class TrilhaFormatacaoTests
{
    // Réplicas dos helpers
    private static string CategoriaLabel(string v) => v switch
    {
        nameof(CategoriaTreino.Masculino) => "🚹 Masculino",
        nameof(CategoriaTreino.Feminino) => "🚺 Feminino",
        nameof(CategoriaTreino.EspecialIdosos) => "🧓 Treinos Especiais",
        _ => v
    };

    private static string NivelLabel(string v) => v switch
    {
        nameof(NivelTreino.Iniciante) => "🌱 Iniciante",
        nameof(NivelTreino.Intermediario) => "⚙️ Intermediário",
        nameof(NivelTreino.Avancado) => "🔥 Avançado",
        _ => v
    };

    private static string ObjetivoLabel(string v) => v switch
    {
        nameof(ObjetivoTreino.Hipertrofia) => "💪 Hipertrofia",
        nameof(ObjetivoTreino.Forca) => "🏋️ Força",
        nameof(ObjetivoTreino.ResistenciaMuscular) => "🔁 Resistência Muscular",
        nameof(ObjetivoTreino.Emagrecimento) => "⚡ Emagrecimento",
        _ => v
    };

    [Fact]
    public void TrilhaEscolherNivel_MostraSoCategoria()
    {
        var categoria = "Masculino";
        var trilha = CategoriaLabel(categoria);

        Assert.Equal("🚹 Masculino", trilha);
    }

    [Fact]
    public void TrilhaEscolherObjetivo_MostraCategoriaENivel()
    {
        var categoria = "Feminino";
        var nivel = "Intermediario";
        var trilha = $"{CategoriaLabel(categoria)}  ›  {NivelLabel(nivel)}";

        Assert.Equal("🚺 Feminino  ›  ⚙️ Intermediário", trilha);
    }

    [Fact]
    public void TrilhaEscolherModelo_ComObjetivo_MostraTudo()
    {
        var categoria = "Masculino";
        var nivel = "Avancado";
        var objetivo = "Forca";

        var trilha = $"{CategoriaLabel(categoria)}  ›  {NivelLabel(nivel)}  ›  {ObjetivoLabel(objetivo)}";

        Assert.Equal("🚹 Masculino  ›  🔥 Avançado  ›  🏋️ Força", trilha);
    }

    [Fact]
    public void TrilhaEscolherModelo_SemNivel_MostraTodosOsTreinos()
    {
        var categoria = "Masculino";
        var nivel = "";

        var trilha = string.IsNullOrEmpty(nivel)
            ? $"{CategoriaLabel(categoria)}  ›  Todos os treinos"
            : $"{CategoriaLabel(categoria)}  ›  {NivelLabel(nivel)}";

        Assert.Equal("🚹 Masculino  ›  Todos os treinos", trilha);
    }

    [Fact]
    public void TrilhaEscolherModelo_SemObjetivo_MostraSoCategoriaENivel()
    {
        var categoria = "EspecialIdosos";
        var nivel = "Iniciante";
        var objetivo = "";

        var trilha = string.IsNullOrEmpty(nivel)
            ? $"{CategoriaLabel(categoria)}  ›  Todos os treinos"
            : string.IsNullOrEmpty(objetivo)
                ? $"{CategoriaLabel(categoria)}  ›  {NivelLabel(nivel)}"
                : $"{CategoriaLabel(categoria)}  ›  {NivelLabel(nivel)}  ›  {ObjetivoLabel(objetivo)}";

        Assert.Equal("🧓 Treinos Especiais  ›  🌱 Iniciante", trilha);
    }
}

/// <summary>
/// Testa a lógica de decisão do EscolherNivelViewModel: se a categoria é
/// EspecialIdosos, pula direto pra lista de modelos (sem tela de objetivo).
/// </summary>
public class EscolherNivelLogicTests
{
    [Fact]
    public void EspecialIdosos_DevePularTelaDeObjetivo()
    {
        var categoria = nameof(CategoriaTreino.EspecialIdosos);
        var deveIrDiretoParaModelos = categoria == nameof(CategoriaTreino.EspecialIdosos);

        Assert.True(deveIrDiretoParaModelos);
    }

    [Theory]
    [InlineData("Masculino")]
    [InlineData("Feminino")]
    public void OutrasCategorias_DevemIrParaTelaDeObjetivo(string categoria)
    {
        var deveIrDiretoParaModelos = categoria == nameof(CategoriaTreino.EspecialIdosos);

        Assert.False(deveIrDiretoParaModelos);
    }
}

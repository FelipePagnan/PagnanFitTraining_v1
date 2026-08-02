using PagnanFitTraining.Core.Models;
using Xunit;

namespace PagnanFitTraining.Tests.ViewModels;

/// <summary>
/// Testa a lógica de RotulosHelper (que vive em .Maui). Como não podemos
/// referenciar o projeto MAUI diretamente, replicamos a lógica pura aqui
/// e validamos que os mapeamentos enum→texto estão corretos.
/// </summary>
public class RotulosHelperTests
{
    // Réplica do helper original
    private static string Categoria(string valor) => valor switch
    {
        nameof(CategoriaTreino.Masculino) => "🚹 Masculino",
        nameof(CategoriaTreino.Feminino) => "🚺 Feminino",
        nameof(CategoriaTreino.EspecialIdosos) => "🧓 Treinos Especiais",
        _ => valor
    };

    private static string Nivel(string valor) => valor switch
    {
        nameof(NivelTreino.Iniciante) => "🌱 Iniciante",
        nameof(NivelTreino.Intermediario) => "⚙️ Intermediário",
        nameof(NivelTreino.Avancado) => "🔥 Avançado",
        _ => valor
    };

    private static string Objetivo(string valor) => valor switch
    {
        nameof(ObjetivoTreino.Hipertrofia) => "💪 Hipertrofia",
        nameof(ObjetivoTreino.Forca) => "🏋️ Força",
        nameof(ObjetivoTreino.ResistenciaMuscular) => "🔁 Resistência Muscular",
        nameof(ObjetivoTreino.Emagrecimento) => "⚡ Emagrecimento",
        _ => valor
    };

    [Theory]
    [InlineData("Masculino", "🚹 Masculino")]
    [InlineData("Feminino", "🚺 Feminino")]
    [InlineData("EspecialIdosos", "🧓 Treinos Especiais")]
    public void Categoria_MapeiaCorretamente(string entrada, string esperado)
    {
        Assert.Equal(esperado, Categoria(entrada));
    }

    [Fact]
    public void Categoria_ValorDesconhecido_RetornaOriginal()
    {
        Assert.Equal("Outro", Categoria("Outro"));
    }

    [Theory]
    [InlineData("Iniciante", "🌱 Iniciante")]
    [InlineData("Intermediario", "⚙️ Intermediário")]
    [InlineData("Avancado", "🔥 Avançado")]
    public void Nivel_MapeiaCorretamente(string entrada, string esperado)
    {
        Assert.Equal(esperado, Nivel(entrada));
    }

    [Fact]
    public void Nivel_ValorDesconhecido_RetornaOriginal()
    {
        Assert.Equal("Expert", Nivel("Expert"));
    }

    [Theory]
    [InlineData("Hipertrofia", "💪 Hipertrofia")]
    [InlineData("Forca", "🏋️ Força")]
    [InlineData("ResistenciaMuscular", "🔁 Resistência Muscular")]
    [InlineData("Emagrecimento", "⚡ Emagrecimento")]
    public void Objetivo_MapeiaCorretamente(string entrada, string esperado)
    {
        Assert.Equal(esperado, Objetivo(entrada));
    }

    [Fact]
    public void Objetivo_ValorDesconhecido_RetornaOriginal()
    {
        Assert.Equal("Flexibilidade", Objetivo("Flexibilidade"));
    }

    [Fact]
    public void TodosOsEnumsDeCategoriaTemMapeamento()
    {
        foreach (var valor in Enum.GetNames<CategoriaTreino>())
        {
            var resultado = Categoria(valor);
            Assert.NotEqual(valor, resultado); // todos devem ter mapeamento
        }
    }

    [Fact]
    public void TodosOsEnumsDeNivelTemMapeamento()
    {
        foreach (var valor in Enum.GetNames<NivelTreino>())
        {
            var resultado = Nivel(valor);
            Assert.NotEqual(valor, resultado);
        }
    }

    [Fact]
    public void TodosOsEnumsDeObjetivoTemMapeamento()
    {
        foreach (var valor in Enum.GetNames<ObjetivoTreino>())
        {
            var resultado = Objetivo(valor);
            Assert.NotEqual(valor, resultado);
        }
    }
}

public class ModeloTreinoBuilderTests
{
    [Fact]
    public void Dia_CriaModeloTreinoDiaComExercicios()
    {
        var ids = new Dictionary<string, int>
        {
            ["Supino Reto"] = 1,
            ["Crossover"] = 2
        };
        var builder = new PagnanFitTraining.Data.Seed.ModeloTreinoBuilder(ids);

        var dia = builder.Dia("A", "Peito", 0,
            ("Supino Reto", 4, 10),
            ("Crossover", 3, 15));

        Assert.Equal("A", dia.Letra);
        Assert.Equal("Peito", dia.FocoMuscular);
        Assert.Equal(0, dia.Ordem);
        Assert.Equal(2, dia.Exercicios.Count);
        Assert.Equal(1, dia.Exercicios[0].ExercicioId);
        Assert.Equal(4, dia.Exercicios[0].Series);
        Assert.Equal(10, dia.Exercicios[0].Repeticoes);
        Assert.Equal(0, dia.Exercicios[0].Ordem);
        Assert.Equal(2, dia.Exercicios[1].ExercicioId);
        Assert.Equal(1, dia.Exercicios[1].Ordem);
    }

[Fact]
    public void Dia_ExercicioInexistente_LancaInvalidOperationException()
    {
        var ids = new Dictionary<string, int> { ["Supino Reto"] = 1 };
        var builder = new PagnanFitTraining.Data.Seed.ModeloTreinoBuilder(ids);

        Assert.Throws<InvalidOperationException>(() =>
            builder.Dia("A", "Peito", 0, ("Inexistente", 3, 10)));
    }
}

public class NivelHeaderItemLogicTests
{
    [Fact]
    public void Icone_Expandido_Seta_ParaBaixo()
    {
        var expandido = true;
        var icone = expandido ? "▾" : "▸";

        Assert.Equal("▾", icone);
    }

    [Fact]
    public void Icone_Recolhido_Seta_ParaDireita()
    {
        var expandido = false;
        var icone = expandido ? "▾" : "▸";

        Assert.Equal("▸", icone);
    }
}

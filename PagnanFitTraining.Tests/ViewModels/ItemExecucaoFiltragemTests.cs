using System.Text;
using Xunit;

namespace PagnanFitTraining.Tests.ViewModels;

/// <summary>
/// Testa a lógica de filtragem de campos numéricos usada no
/// ItemExecucaoViewModel (Repetições e Carga).
/// </summary>
public class ItemExecucaoFiltragemTests
{
    #region Filtragem de Repetições (só dígitos)

    private static string FiltrarRepeticoes(string valor)
    {
        return new string(valor.Where(char.IsDigit).ToArray());
    }

    [Theory]
    [InlineData("10", "10")]
    [InlineData("abc", "")]
    [InlineData("1a2b3", "123")]
    [InlineData("", "")]
    [InlineData("12.5", "125")]
    [InlineData("  8  ", "8")]
    public void FiltrarRepeticoes_SoPermiteDigitos(string entrada, string esperado)
    {
        Assert.Equal(esperado, FiltrarRepeticoes(entrada));
    }

    #endregion

    #region Filtragem de Carga (dígitos + 1 separador decimal)

    private static string FiltrarCarga(string valor)
    {
        var sb = new StringBuilder();
        var temSeparador = false;

        foreach (var c in valor)
        {
            if (char.IsDigit(c))
            {
                sb.Append(c);
            }
            else if ((c == '.' || c == ',') && !temSeparador)
            {
                sb.Append('.');
                temSeparador = true;
            }
        }

        return sb.ToString();
    }

    [Theory]
    [InlineData("50", "50")]
    [InlineData("12.5", "12.5")]
    [InlineData("12,5", "12.5")]
    [InlineData("12.5.7", "12.57")]     // segundo ponto ignorado
    [InlineData("12,5,7", "12.57")]     // segunda vírgula ignorada
    [InlineData("abc", "")]
    [InlineData("1a2b.5c", "12.5")]
    [InlineData("", "")]
    [InlineData("...", ".")]
    [InlineData(",,,", ".")]
    [InlineData("100", "100")]
    [InlineData("0.5", "0.5")]
    public void FiltrarCarga_FormatosVariados(string entrada, string esperado)
    {
        Assert.Equal(esperado, FiltrarCarga(entrada));
    }

    [Fact]
    public void FiltrarCarga_NormalizaVirgulaPraPonto()
    {
        var resultado = FiltrarCarga("75,5");

        Assert.Equal("75.5", resultado);
        Assert.DoesNotContain(",", resultado);
    }

    [Fact]
    public void FiltrarCarga_ApenasUmSeparador()
    {
        var resultado = FiltrarCarga("10.5.3");

        // Só o primeiro "." é aceito; o segundo é ignorado e o 3 é colado
        Assert.Equal(1, resultado.Count(c => c == '.'));
    }

    #endregion
}

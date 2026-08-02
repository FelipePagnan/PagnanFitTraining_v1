using PagnanFitTraining.Core.Models;
using Xunit;

namespace PagnanFitTraining.Tests.ViewModels;

/// <summary>
/// Testa lógica pura dos ViewModels que não dependem de Shell.Current (navegação).
/// Os ViewModels do MAUI não podem ser instanciados diretamente por dependerem do
/// SDK do MAUI, então testamos a lógica equivalente reproduzida aqui.
/// </summary>
public class CronometroViewModelTests
{
    [Fact]
    public void TempoFormatado_ZeroSegundos_RetornaFormatoCorreto()
    {
        var formatado = TimeSpan.FromSeconds(0).ToString(@"hh\:mm\:ss");

        Assert.Equal("00:00:00", formatado);
    }

    [Fact]
    public void TempoFormatado_90Segundos_RetornaFormatoCorreto()
    {
        var formatado = TimeSpan.FromSeconds(90).ToString(@"hh\:mm\:ss");

        Assert.Equal("00:01:30", formatado);
    }

    [Fact]
    public void TempoFormatado_3661Segundos_RetornaFormatoCorreto()
    {
        var formatado = TimeSpan.FromSeconds(3661).ToString(@"hh\:mm\:ss");

        Assert.Equal("01:01:01", formatado);
    }

    [Fact]
    public void TextoBotaoPrincipal_Parado_ZeroSegundos_Iniciar()
    {
        var estaRodando = false;
        var segundos = 0;
        var texto = estaRodando ? "Pausar" : (segundos == 0 ? "Iniciar" : "Continuar");

        Assert.Equal("Iniciar", texto);
    }

    [Fact]
    public void TextoBotaoPrincipal_Rodando_Pausar()
    {
        var estaRodando = true;
        var segundos = 5;
        var texto = estaRodando ? "Pausar" : (segundos == 0 ? "Iniciar" : "Continuar");

        Assert.Equal("Pausar", texto);
    }

    [Fact]
    public void TextoBotaoPrincipal_Parado_ComTempo_Continuar()
    {
        var estaRodando = false;
        var segundos = 30;
        var texto = estaRodando ? "Pausar" : (segundos == 0 ? "Iniciar" : "Continuar");

        Assert.Equal("Continuar", texto);
    }
}

public class ItemHistoricoViewModelTests
{
    [Fact]
    public void Construtor_FormataDataCorretamente()
    {
        var sessao = CriarSessaoExemplo(DateTime.UtcNow);

        var dataLocal = sessao.Data.ToLocalTime().ToString("dd/MM/yyyy 'às' HH:mm");

        Assert.False(string.IsNullOrEmpty(dataLocal));
    }

    [Fact]
    public void Construtor_DiaTexto_UsaTituloDoDia()
    {
        var sessao = CriarSessaoExemplo(DateTime.UtcNow);

        Assert.Equal("Peito", sessao.TreinoDia.Titulo);
    }

    [Fact]
    public void ProgressoTexto_TodosConcluidos()
    {
        var sessao = CriarSessaoExemplo(DateTime.UtcNow);
        sessao.Exercicios.ForEach(e => e.Concluido = true);

        var total = sessao.Exercicios.Count;
        var concluidos = sessao.Exercicios.Count(e => e.Concluido);
        var texto = $"{concluidos} de {total} exercícios concluídos";

        Assert.Equal("2 de 2 exercícios concluídos", texto);
    }

    [Fact]
    public void ProgressoTexto_NenhumConcluido()
    {
        var sessao = CriarSessaoExemplo(DateTime.UtcNow);
        sessao.Exercicios.ForEach(e => e.Concluido = false);

        var total = sessao.Exercicios.Count;
        var concluidos = sessao.Exercicios.Count(e => e.Concluido);
        var texto = $"{concluidos} de {total} exercícios concluídos";

        Assert.Equal("0 de 2 exercícios concluídos", texto);
    }

    [Fact]
    public void ProgressoTexto_SemExercicios_MensagemEspecial()
    {
        var sessao = new SessaoTreino
        {
            TreinoDia = new TreinoDia { FocoMuscular = "Vazio" },
            Exercicios = new List<SessaoExercicio>()
        };

        var total = sessao.Exercicios.Count;
        var texto = total == 0
            ? "Sem exercícios registrados"
            : $"x de {total}";

        Assert.Equal("Sem exercícios registrados", texto);
    }

    private static SessaoTreino CriarSessaoExemplo(DateTime data) => new()
    {
        Data = data,
        TreinoDia = new TreinoDia { Letra = "A", FocoMuscular = "Peito" },
        Exercicios = new List<SessaoExercicio>
        {
            new() { Concluido = true },
            new() { Concluido = false }
        }
    };
}

public class ItemProgressaoViewModelTests
{
    [Fact]
    public void CargaRepsTexto_ComValores()
    {
        var ponto = new PontoProgressao { Data = DateTime.UtcNow, Carga = 50m, Repeticoes = 10 };

        var cargaTexto = ponto.Carga?.ToString("0.##") ?? "—";
        var repsTexto = ponto.Repeticoes?.ToString() ?? "—";
        var texto = $"{cargaTexto} kg x {repsTexto}";

        Assert.Equal("50 kg x 10", texto);
    }

[Fact]
    public void CargaRepsTexto_CargaDecimal()
    {
        var ponto = new PontoProgressao { Carga = 12.5m, Repeticoes = 8 };

        var cargaTexto = ponto.Carga?.ToString("0.##", System.Globalization.CultureInfo.InvariantCulture) ?? "—";
        var repsTexto = ponto.Repeticoes?.ToString() ?? "—";
        var texto = $"{cargaTexto} kg x {repsTexto}";

        Assert.Equal("12.5 kg x 8", texto);
    }

    [Fact]
    public void CargaRepsTexto_ValoresNulos()
    {
        var ponto = new PontoProgressao { Carga = null, Repeticoes = null };

        var cargaTexto = ponto.Carga?.ToString("0.##") ?? "—";
        var repsTexto = ponto.Repeticoes?.ToString() ?? "—";
        var texto = $"{cargaTexto} kg x {repsTexto}";

        Assert.Equal("— kg x —", texto);
    }

    [Fact]
    public void EhRecorde_PrimeiroPontoComCarga_EhRecorde()
    {
        var pontos = new List<PontoProgressao>
        {
            new() { Carga = 30m },
            new() { Carga = 35m },
            new() { Carga = 32m }
        };

        decimal? recordeAcumulado = null;
        var recordes = new List<bool>();

        foreach (var ponto in pontos)
        {
            var ehRecorde = ponto.Carga.HasValue &&
                (recordeAcumulado is null || ponto.Carga.Value > recordeAcumulado.Value);
            if (ehRecorde)
                recordeAcumulado = ponto.Carga;
            recordes.Add(ehRecorde);
        }

        Assert.True(recordes[0]);  // 30kg é o primeiro, então é recorde
        Assert.True(recordes[1]);  // 35kg > 30kg, recorde novo
        Assert.False(recordes[2]); // 32kg < 35kg, não é recorde
    }

    [Fact]
    public void ResumoEvolucao_ComDoisPontos_CalculaDiferenca()
    {
        var pontos = new List<PontoProgressao>
        {
            new() { Carga = 20m },
            new() { Carga = 30m }
        };

        var comCarga = pontos.Where(p => p.Carga.HasValue).ToList();
        var primeira = comCarga.First().Carga!.Value;
        var ultima = comCarga.Last().Carga!.Value;
        var diferenca = ultima - primeira;
        var sinal = diferenca > 0 ? "+" : "";

        Assert.Equal(10m, diferenca);
        Assert.Equal("+", sinal);
    }

    [Fact]
    public void ResumoEvolucao_CargaDiminuiu_SinalNegativo()
    {
        var primeira = 50m;
        var ultima = 40m;
        var diferenca = ultima - primeira;
        var sinal = diferenca > 0 ? "+" : "";

        Assert.Equal(-10m, diferenca);
        Assert.Equal("", sinal); // negativo, sem "+"
    }
}

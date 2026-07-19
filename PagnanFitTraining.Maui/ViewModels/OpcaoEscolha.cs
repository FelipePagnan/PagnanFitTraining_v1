namespace PagnanFitTraining.Maui.ViewModels;

/// <summary>Um item simples (ícone + texto) usado nas telas de navegação em cascata do "Usar treino montado".</summary>
public class OpcaoEscolha
{
    public string Texto { get; }
    public string Icone { get; }
    public string Valor { get; } // nome do enum, usado como parâmetro de rota

    // Cor de destaque opcional por trás do ícone (usada só na tela de categoria, por enquanto).
    public Color CorAccento { get; }

    public OpcaoEscolha(string texto, string icone, string valor, Color? corAccento = null)
    {
        Texto = texto;
        Icone = icone;
        Valor = valor;
        CorAccento = corAccento ?? Color.FromArgb("#2E2E38");
    }
}

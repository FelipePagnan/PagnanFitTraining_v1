namespace PagnanFitTraining.Maui.ViewModels;

public class OpcaoEscolha
{
    public string Texto { get; }
    public string Icone { get; }
    public string Valor { get; } 

    public Color CorAccento { get; }

    public OpcaoEscolha(string texto, string icone, string valor, Color? corAccento = null)
    {
        Texto = texto;
        Icone = icone;
        Valor = valor;
        CorAccento = corAccento ?? Color.FromArgb("#2E2E38");
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

[QueryProperty(nameof(Categoria), "Categoria")]
public partial class EscolherNivelViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Trilha))]
    private string categoria = string.Empty;

    public string Trilha => RotulosHelper.Categoria(Categoria);

    public List<OpcaoEscolha> Opcoes { get; } = new()
    {
        new("Iniciante", "🌱", nameof(NivelTreino.Iniciante)),
        new("Intermediário", "⚙️", nameof(NivelTreino.Intermediario)),
        new("Avançado", "🔥", nameof(NivelTreino.Avancado)),
    };

    public async Task SelecionarAsync(OpcaoEscolha opcao)
    {
        // Treinos Especiais não se dividem por objetivo — vai direto pra lista.
        if (Categoria == nameof(CategoriaTreino.EspecialIdosos))
        {
            await Shell.Current.GoToAsync(
                $"{nameof(Views.EscolherModeloPage)}?Categoria={Categoria}&Nivel={opcao.Valor}");
        }
        else
        {
            await Shell.Current.GoToAsync(
                $"{nameof(Views.EscolherObjetivoPage)}?Categoria={Categoria}&Nivel={opcao.Valor}");
        }
    }
}

using CommunityToolkit.Mvvm.ComponentModel;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

[QueryProperty(nameof(Categoria), "Categoria")]
[QueryProperty(nameof(Nivel), "Nivel")]
public partial class EscolherObjetivoViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Trilha))]
    private string categoria = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Trilha))]
    private string nivel = string.Empty;

    public string Trilha => $"{RotulosHelper.Categoria(Categoria)}  ›  {RotulosHelper.Nivel(Nivel)}";

    public List<OpcaoEscolha> Opcoes { get; } = new()
    {
        new("Hipertrofia", "💪", nameof(ObjetivoTreino.Hipertrofia)),
        new("Força", "🏋️", nameof(ObjetivoTreino.Forca)),
        new("Resistência Muscular", "🔁", nameof(ObjetivoTreino.ResistenciaMuscular)),
        new("Emagrecimento", "⚡", nameof(ObjetivoTreino.Emagrecimento)),
    };

    public async Task SelecionarAsync(OpcaoEscolha opcao)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(Views.EscolherModeloPage)}?Categoria={Categoria}&Nivel={Nivel}&Objetivo={opcao.Valor}");
    }
}

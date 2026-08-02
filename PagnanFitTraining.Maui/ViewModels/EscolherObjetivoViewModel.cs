using CommunityToolkit.Mvvm.ComponentModel;
using PagnanFitTraining.Maui;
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
        new("Hipertrofia", AppIcons.FitnessCenter, nameof(ObjetivoTreino.Hipertrofia)),
        new("Força", AppIcons.SportsGymnastics, nameof(ObjetivoTreino.Forca)),
        new("Resistência Muscular", AppIcons.Repeat, nameof(ObjetivoTreino.ResistenciaMuscular)),
        new("Emagrecimento", AppIcons.Bolt, nameof(ObjetivoTreino.Emagrecimento)),
    };

    public async Task SelecionarAsync(OpcaoEscolha opcao)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(Views.EscolherModeloPage)}?Categoria={Categoria}&Nivel={Nivel}&Objetivo={opcao.Valor}");
    }
}

using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

/// <summary>
/// Escolhe qual template usar para cada item da lista achatada em SelecionarExercicioPage:
/// cabeçalho de grupo (GrupoHeaderItem) ou card de exercício (Exercicio).
/// </summary>
public class ExercicioTemplateSelector : DataTemplateSelector
{
    public DataTemplate? HeaderTemplate { get; set; }
    public DataTemplate? ItemTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        return item is GrupoHeaderItem ? HeaderTemplate! : ItemTemplate!;
    }
}
using PagnanFitTraining.Maui.ViewModels;

namespace PagnanFitTraining.Maui.Views;

/// <summary>
/// Escolhe qual template usar na lista de "Todos os treinos disponíveis":
/// cabeçalho de nível (NivelHeaderItem) ou card de modelo de treino (ModeloTreino).
/// </summary>
public class ModeloTreinoTemplateSelector : DataTemplateSelector
{
    public DataTemplate? HeaderTemplate { get; set; }
    public DataTemplate? ItemTemplate { get; set; }

    protected override DataTemplate OnSelectTemplate(object item, BindableObject container)
    {
        return item is NivelHeaderItem ? HeaderTemplate! : ItemTemplate!;
    }
}

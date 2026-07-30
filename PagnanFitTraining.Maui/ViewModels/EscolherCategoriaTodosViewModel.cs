using PagnanFitTraining.Maui;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

public class EscolherCategoriaTodosViewModel
{
    public List<OpcaoEscolha> Opcoes { get; } = new()
    {
        new("Masculino", AppIcons.Male, nameof(CategoriaTreino.Masculino), Color.FromArgb("#4A90D9")),
        new("Feminino", AppIcons.Female, nameof(CategoriaTreino.Feminino), Color.FromArgb("#D96BA0")),
        new("Treinos Especiais (Idosos)", AppIcons.Elderly, nameof(CategoriaTreino.EspecialIdosos), Color.FromArgb("#D9A24A")),
    };

    public async Task SelecionarAsync(OpcaoEscolha opcao)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(Views.EscolherModeloPage)}?Categoria={opcao.Valor}");
    }
}

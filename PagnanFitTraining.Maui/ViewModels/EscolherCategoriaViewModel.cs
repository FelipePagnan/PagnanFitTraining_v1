using System.Windows.Input;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

public class EscolherCategoriaViewModel
{
    public List<OpcaoEscolha> Opcoes { get; } = new()
    {
        new("Masculino", "🚹", nameof(CategoriaTreino.Masculino), Color.FromArgb("#4A90D9")),
        new("Feminino", "🚺", nameof(CategoriaTreino.Feminino), Color.FromArgb("#D96BA0")),
        new("Treinos Especiais (Idosos)", "🧓", nameof(CategoriaTreino.EspecialIdosos), Color.FromArgb("#D9A24A")),
    };

    public ICommand AbrirTodosOsTreinosCommand { get; }

    public EscolherCategoriaViewModel()
    {
        AbrirTodosOsTreinosCommand = new Command(async () =>
            await Shell.Current.GoToAsync(nameof(Views.EscolherCategoriaTodosPage)));
    }

    public async Task SelecionarAsync(OpcaoEscolha opcao)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(Views.EscolherNivelPage)}?Categoria={opcao.Valor}");
    }
}

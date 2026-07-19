using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

/// <summary>
/// Mesmas 3 categorias da tela normal de "Usar treino montado", mas aqui
/// selecionar uma categoria vai direto pra lista com TODOS os modelos dela,
/// sem passar pelos filtros de nível/objetivo.
/// </summary>
public class EscolherCategoriaTodosViewModel
{
    public List<OpcaoEscolha> Opcoes { get; } = new()
    {
        new("Masculino", "🚹", nameof(CategoriaTreino.Masculino), Color.FromArgb("#4A90D9")),
        new("Feminino", "🚺", nameof(CategoriaTreino.Feminino), Color.FromArgb("#D96BA0")),
        new("Treinos Especiais (Idosos)", "🧓", nameof(CategoriaTreino.EspecialIdosos), Color.FromArgb("#D9A24A")),
    };

    public async Task SelecionarAsync(OpcaoEscolha opcao)
    {
        // Sem Nivel/Objetivo na rota: o EscolherModeloViewModel entende isso
        // como "sem filtro" e busca tudo daquela categoria de uma vez.
        await Shell.Current.GoToAsync(
            $"{nameof(Views.EscolherModeloPage)}?Categoria={opcao.Valor}");
    }
}

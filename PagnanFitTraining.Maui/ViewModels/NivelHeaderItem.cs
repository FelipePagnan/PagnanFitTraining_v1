using CommunityToolkit.Mvvm.ComponentModel;
using PagnanFitTraining.Core.Models;

namespace PagnanFitTraining.Maui.ViewModels;

/// <summary>
/// Cabeçalho de seção (Iniciante/Intermediário/Avançado) usado na lista
/// achatada de "Todos os treinos disponíveis", pra separar os modelos por
/// nível. Pode ser expandido/recolhido, igual ao GrupoHeaderItem da tela
/// de selecionar exercício.
/// </summary>
public partial class NivelHeaderItem : ObservableObject
{
    public string Titulo { get; }
    public List<ModeloTreino> Modelos { get; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Icone))]
    private bool expandido;

    public string Icone => Expandido ? "▾" : "▸";

    public NivelHeaderItem(string titulo, List<ModeloTreino> modelos, bool expandido = true)
    {
        Titulo = titulo;
        Modelos = modelos;
        this.expandido = expandido;
    }
}

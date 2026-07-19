using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Core.Services;
using PagnanFitTraining.Maui.Popups;

namespace PagnanFitTraining.Maui.ViewModels;

[QueryProperty(nameof(ModeloId), "ModeloId")]
public partial class ModeloTreinoDetalheViewModel : ObservableObject
{
    private readonly IModeloTreinoRepository _modeloTreinoRepository;
    private readonly ITreinoRepository _treinoRepository;
    private readonly ISessaoUsuarioService _sessaoUsuarioService;

    [ObservableProperty]
    private int modeloId;

    [ObservableProperty]
    private ModeloTreino? modelo;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoEstaCarregando))]
    private bool estaCarregando;

    public bool NaoEstaCarregando => !EstaCarregando;

    [ObservableProperty]
    private bool estaSalvando;

    public ModeloTreinoDetalheViewModel(
        IModeloTreinoRepository modeloTreinoRepository,
        ITreinoRepository treinoRepository,
        ISessaoUsuarioService sessaoUsuarioService)
    {
        _modeloTreinoRepository = modeloTreinoRepository;
        _treinoRepository = treinoRepository;
        _sessaoUsuarioService = sessaoUsuarioService;
    }

    public async Task CarregarAsync()
    {
        if (ModeloId == 0)
            return;

        EstaCarregando = true;
        Modelo = await _modeloTreinoRepository.ObterPorIdComDetalhesAsync(ModeloId);
        EstaCarregando = false;
    }

    [RelayCommand]
    private async Task UsarEsteTreinoAsync()
    {
        if (Modelo is null)
            return;

        var usuario = await _sessaoUsuarioService.ObterUsuarioAtualAsync();
        if (usuario is null)
            return;

        EstaSalvando = true;

        var treino = TreinoFactory.CriarAPartirDeModelo(Modelo, usuario.Id);
        await _treinoRepository.SalvarAsync(treino);

        EstaSalvando = false;

        await Shell.Current.MostrarInfoAsync(
            "Treino adicionado!",
            $"\"{treino.Nome}\" foi adicionado aos seus treinos.");

        // Volta para a Home (raiz do Shell)
        await Shell.Current.GoToAsync("//MainPage");
    }
}

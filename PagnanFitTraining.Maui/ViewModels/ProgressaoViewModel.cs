using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Maui.Popups;

namespace PagnanFitTraining.Maui.ViewModels;

public partial class ProgressaoViewModel : ObservableObject
{
    private readonly ISessaoTreinoRepository _sessaoRepository;
    private readonly ISessaoUsuarioService _sessaoUsuarioService;

    public ObservableCollection<Exercicio> Exercicios { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoEstaCarregando))]
    private bool estaCarregando;

    public bool NaoEstaCarregando => !EstaCarregando;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemExercicios))]
    private bool listaVazia;

    public bool TemExercicios => !ListaVazia;

    public ProgressaoViewModel(ISessaoTreinoRepository sessaoRepository, ISessaoUsuarioService sessaoUsuarioService)
    {
        _sessaoRepository = sessaoRepository;
        _sessaoUsuarioService = sessaoUsuarioService;
    }

    public async Task CarregarAsync()
    {
        EstaCarregando = true;

        try
        {
            var usuario = await _sessaoUsuarioService.ObterUsuarioAtualAsync();

            Exercicios.Clear();

            if (usuario is not null)
            {
                var exercicios = await _sessaoRepository.ListarExerciciosComHistoricoAsync(usuario.Id);
                foreach (var exercicio in exercicios)
                    Exercicios.Add(exercicio);
            }

            ListaVazia = Exercicios.Count == 0;
        }
        catch (Exception ex)
        {
            try
            {
                var path = Path.Combine(FileSystem.AppDataDirectory, "erro_progressao.txt");
                File.WriteAllText(path, $"[{DateTime.Now}]{Environment.NewLine}{ex}");
            }
            catch { /* se nem isso funcionar, mostra só o alerta */ }

            await Shell.Current.MostrarInfoAsync("Erro ao carregar progressão", $"{ex.GetType().Name}: {ex.Message}");
        }

        EstaCarregando = false;
    }

    public async Task SelecionarExercicioAsync(Exercicio exercicio)
    {
        await Shell.Current.GoToAsync(
            $"{nameof(Views.ProgressaoExercicioDetalhePage)}?ExercicioId={exercicio.Id}&NomeExercicio={Uri.EscapeDataString(exercicio.Nome)}");
    }
}

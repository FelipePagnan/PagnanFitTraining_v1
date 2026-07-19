using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Core.Utils;
using PagnanFitTraining.Maui.Popups;

namespace PagnanFitTraining.Maui.ViewModels;

public partial class ConfiguracoesViewModel : ObservableObject
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ISessaoUsuarioService _sessaoUsuarioService;
    private Usuario? _usuario;

    [ObservableProperty]
    private string nome = string.Empty;

    [ObservableProperty]
    private string generoSelecionado = nameof(GeneroUsuario.NaoDeclarado);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    private string mensagemErro = string.Empty;

    public bool TemErro => !string.IsNullOrEmpty(MensagemErro);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoEstaCarregando))]
    private bool estaCarregando;

    public bool NaoEstaCarregando => !EstaCarregando;

    [ObservableProperty]
    private bool estaSalvando;

    // --- Exclusão de perfil ---

    [ObservableProperty]
    private bool exibindoConfirmacaoExclusao;

    [ObservableProperty]
    private string pinExclusao = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErroExclusao))]
    private string mensagemErroExclusao = string.Empty;

    public bool TemErroExclusao => !string.IsNullOrEmpty(MensagemErroExclusao);

    [ObservableProperty]
    private bool estaExcluindo;

    public ConfiguracoesViewModel(IUsuarioRepository usuarioRepository, ISessaoUsuarioService sessaoUsuarioService)
    {
        _usuarioRepository = usuarioRepository;
        _sessaoUsuarioService = sessaoUsuarioService;
    }

    public async Task CarregarAsync()
    {
        EstaCarregando = true;

        _usuario = await _sessaoUsuarioService.ObterUsuarioAtualAsync();

        if (_usuario is not null)
        {
            Nome = _usuario.Nome;
            GeneroSelecionado = _usuario.Genero.ToString();
        }

        EstaCarregando = false;
    }

    [RelayCommand]
    private async Task SalvarAsync()
    {
        MensagemErro = string.Empty;

        if (_usuario is null)
            return;

        if (string.IsNullOrWhiteSpace(Nome))
        {
            MensagemErro = "Digite seu nome.";
            return;
        }

        EstaSalvando = true;

        _usuario.Nome = Nome.Trim();
        _usuario.Genero = Enum.Parse<GeneroUsuario>(GeneroSelecionado);

        await _usuarioRepository.AtualizarAsync(_usuario);

        EstaSalvando = false;

        await Shell.Current.MostrarInfoAsync("Salvo!", "Suas informações foram atualizadas.");
    }

    [RelayCommand]
    private void AbrirConfirmacaoExclusao()
    {
        PinExclusao = string.Empty;
        MensagemErroExclusao = string.Empty;
        ExibindoConfirmacaoExclusao = true;
    }

    [RelayCommand]
    private void CancelarExclusao()
    {
        ExibindoConfirmacaoExclusao = false;
        PinExclusao = string.Empty;
        MensagemErroExclusao = string.Empty;
    }

    [RelayCommand]
    private async Task ConfirmarExclusaoAsync()
    {
        if (_usuario is null)
            return;

        MensagemErroExclusao = string.Empty;

        if (string.IsNullOrWhiteSpace(PinExclusao) || PinExclusao.Length != 4 || !PinExclusao.All(char.IsDigit))
        {
            MensagemErroExclusao = "Digite o PIN de 4 números.";
            return;
        }

        if (PinHasher.Hash(PinExclusao) != _usuario.PinHash)
        {
            MensagemErroExclusao = "PIN incorreto.";
            return;
        }

        EstaExcluindo = true;

        await _usuarioRepository.ExcluirAsync(_usuario.Id);
        await _sessaoUsuarioService.EncerrarSessaoAsync();

        EstaExcluindo = false;
        ExibindoConfirmacaoExclusao = false;

        await Shell.Current.GoToAsync("//PerfilPage");
    }
}

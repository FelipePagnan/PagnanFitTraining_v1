using System.Collections.ObjectModel;
using System.Linq;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PagnanFitTraining.Core.Interfaces;
using PagnanFitTraining.Core.Models;
using PagnanFitTraining.Core.Utils;

namespace PagnanFitTraining.Maui.ViewModels;

public partial class PerfilViewModel : ObservableObject
{
    private readonly IUsuarioRepository _usuarioRepository;
    private readonly ISessaoUsuarioService _sessaoUsuarioService;

    public ObservableCollection<Usuario> Perfis { get; } = new();

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PodeAdicionarPerfil))]
    [NotifyPropertyChangedFor(nameof(TemPerfis))]
    [NotifyPropertyChangedFor(nameof(LimiteDePerfilAtingido))]
    private int totalPerfis;

    public bool PodeAdicionarPerfil => TotalPerfis < Usuario.LimitePerfis;
    public bool TemPerfis => TotalPerfis > 0;
    public bool LimiteDePerfilAtingido => !PodeAdicionarPerfil;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ExibindoFormularioCriacao))]
    private bool exibindoLista = true;

    public bool ExibindoFormularioCriacao => !ExibindoLista;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(PedindoPin))]
    private Usuario? perfilParaLogin;

    public bool PedindoPin => PerfilParaLogin is not null;

    [ObservableProperty]
    private string pinLogin = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErroLogin))]
    private string mensagemErroLogin = string.Empty;

    public bool TemErroLogin => !string.IsNullOrEmpty(MensagemErroLogin);

    [ObservableProperty]
    private string nome = string.Empty;

    [ObservableProperty]
    private string pin = string.Empty;

    [ObservableProperty]
    private string generoSelecionado = nameof(GeneroUsuario.NaoDeclarado);

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    private string mensagemErro = string.Empty;

    public bool TemErro => !string.IsNullOrEmpty(MensagemErro);

    [ObservableProperty]
    private bool estaCarregando;

    public PerfilViewModel(IUsuarioRepository usuarioRepository, ISessaoUsuarioService sessaoUsuarioService)
    {
        _usuarioRepository = usuarioRepository;
        _sessaoUsuarioService = sessaoUsuarioService;
    }

    public async Task VerificarUsuarioExistenteAsync()
    {
        EstaCarregando = true;

        var usuarioAtual = await _sessaoUsuarioService.ObterUsuarioAtualAsync();

        if (usuarioAtual is not null)
        {
            EstaCarregando = false;
            await Shell.Current.GoToAsync("//MainPage");
            return;
        }

        await CarregarPerfisAsync();

        EstaCarregando = false;
    }

    private async Task CarregarPerfisAsync()
    {
        var perfis = await _usuarioRepository.ListarTodosAsync();

        Perfis.Clear();
        foreach (var perfil in perfis)
            Perfis.Add(perfil);

        TotalPerfis = Perfis.Count;

        ExibindoLista = TotalPerfis > 0;
    }

    [RelayCommand]
    private void SelecionarPerfil(Usuario perfil)
    {
        PerfilParaLogin = perfil;
        PinLogin = string.Empty;
        MensagemErroLogin = string.Empty;
    }

    [RelayCommand]
    private void CancelarLogin()
    {
        PerfilParaLogin = null;
        PinLogin = string.Empty;
        MensagemErroLogin = string.Empty;
    }

    [RelayCommand]
    private async Task ConfirmarLoginAsync()
    {
        if (PerfilParaLogin is null)
            return;

        MensagemErroLogin = string.Empty;

        if (string.IsNullOrWhiteSpace(PinLogin) || PinLogin.Length != 4 || !PinLogin.All(char.IsDigit))
        {
            MensagemErroLogin = "Digite o PIN de 4 números.";
            return;
        }

        if (PinHasher.Hash(PinLogin) != PerfilParaLogin.PinHash)
        {
            MensagemErroLogin = "PIN incorreto.";
            return;
        }

        await _sessaoUsuarioService.DefinirUsuarioAtualAsync(PerfilParaLogin.Id);

        PerfilParaLogin = null;
        PinLogin = string.Empty;

        await Shell.Current.GoToAsync("//MainPage");
    }

    [RelayCommand]
    private void MostrarFormularioCriacao()
    {
        if (!PodeAdicionarPerfil)
            return;

        Nome = string.Empty;
        Pin = string.Empty;
        GeneroSelecionado = nameof(GeneroUsuario.NaoDeclarado);
        MensagemErro = string.Empty;
        ExibindoLista = false;
    }

    [RelayCommand]
    private void CancelarCriacao()
    {
        if (TemPerfis)
            ExibindoLista = true;
    }

    [RelayCommand]
    private async Task CriarPerfilAsync()
    {
        MensagemErro = string.Empty;

        if (string.IsNullOrWhiteSpace(Nome))
        {
            MensagemErro = "Digite seu nome.";
            return;
        }

        if (string.IsNullOrWhiteSpace(Pin) || Pin.Length != 4 || !Pin.All(char.IsDigit))
        {
            MensagemErro = "O PIN deve ter exatamente 4 números.";
            return;
        }

        if (!PodeAdicionarPerfil)
        {
            MensagemErro = $"Este dispositivo já tem o máximo de {Usuario.LimitePerfis} perfis.";
            return;
        }

        EstaCarregando = true;

        var usuario = new Usuario
        {
            Nome = Nome.Trim(),
            Genero = Enum.Parse<GeneroUsuario>(GeneroSelecionado),
            PinHash = PinHasher.Hash(Pin)
        };

        try
        {
            await _usuarioRepository.CriarAsync(usuario);
        }
        catch (InvalidOperationException ex)
        {
            MensagemErro = ex.Message;
            EstaCarregando = false;
            return;
        }

        await _sessaoUsuarioService.DefinirUsuarioAtualAsync(usuario.Id);

        EstaCarregando = false;

        await Shell.Current.GoToAsync("//MainPage");
    }
}

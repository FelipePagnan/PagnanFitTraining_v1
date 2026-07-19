using PagnanFitTraining.Maui.Popups;
using Microsoft.Extensions.DependencyInjection;

namespace PagnanFitTraining.Maui;

public partial class AppShell : Shell
{
	public AppShell()
	{
		InitializeComponent();

		Routing.RegisterRoute(nameof(Views.EscolherModeloPage), typeof(Views.EscolherModeloPage));
		Routing.RegisterRoute(nameof(Views.ModeloTreinoDetalhePage), typeof(Views.ModeloTreinoDetalhePage));
		Routing.RegisterRoute(nameof(Views.MeusTreinosPage), typeof(Views.MeusTreinosPage));
		Routing.RegisterRoute(nameof(Views.MeuTreinoDetalhePage), typeof(Views.MeuTreinoDetalhePage));
		Routing.RegisterRoute(nameof(Views.CriarTreinoPage), typeof(Views.CriarTreinoPage));
		Routing.RegisterRoute(nameof(Views.SelecionarExercicioPage), typeof(Views.SelecionarExercicioPage));
		Routing.RegisterRoute(nameof(Views.EscolherCategoriaPage), typeof(Views.EscolherCategoriaPage));
		Routing.RegisterRoute(nameof(Views.EscolherCategoriaTodosPage), typeof(Views.EscolherCategoriaTodosPage));
		Routing.RegisterRoute(nameof(Views.EscolherNivelPage), typeof(Views.EscolherNivelPage));
		Routing.RegisterRoute(nameof(Views.EscolherObjetivoPage), typeof(Views.EscolherObjetivoPage));
		Routing.RegisterRoute(nameof(Views.ExecutarTreinoPage), typeof(Views.ExecutarTreinoPage));
		Routing.RegisterRoute(nameof(Views.HistoricoTreinoPage), typeof(Views.HistoricoTreinoPage));
		Routing.RegisterRoute(nameof(Views.ProgressaoExercicioDetalhePage), typeof(Views.ProgressaoExercicioDetalhePage));
		Routing.RegisterRoute(nameof(Views.ProgressaoPage), typeof(Views.ProgressaoPage));
	}

	private async void OnInicioClicked(object? sender, EventArgs e)
	{
		// O único cronômetro que seria PERDIDO ao voltar pro início é o de
		// descanso da tela "Executar treino": essa página é empilhada (não é
		// uma aba fixa), então sai de memória ao navegarmos pra Início.
		// O Cronômetro dedicado (aba fixa) continua rodando em segundo plano
		// normalmente, então não precisa de nenhum aviso.
		if (Shell.Current.CurrentPage is Views.ExecutarTreinoPage &&
			Shell.Current.CurrentPage.BindingContext is ViewModels.ExecutarTreinoViewModel execViewModel &&
			execViewModel.TimerAtivo)
		{
			var continuar = await this.MostrarConfirmacaoAsync(
				"Cronômetro de descanso em andamento",
				"Você tem um descanso cronometrado rolando neste treino. Se voltar para o início agora, esse cronômetro será perdido. Deseja continuar mesmo assim?",
				"Sim, voltar ao início",
				"Ficar no treino");

			if (!continuar)
				return;
		}

		// GoToAsync sozinho às vezes não reseta a pilha quando já estamos
		// "dentro" da seção Início com páginas empilhadas por cima (ex: veio
		// de Criar Treino ou Selecionar Exercício) — por isso garantimos o
		// reset explicitamente também com PopToRootAsync.
		await Shell.Current.GoToAsync("//MainPage");
		await Shell.Current.Navigation.PopToRootAsync();
	}

	private async void OnConfiguracoesClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//ConfiguracoesPage");
	}

	private async void OnCronometroClicked(object? sender, EventArgs e)
	{
		await Shell.Current.GoToAsync("//CronometroPage");
	}

	private async void OnTrocarPerfilClicked(object? sender, EventArgs e)
	{
		var confirmar = await this.MostrarConfirmacaoAsync(
			"Trocar de perfil",
			"Deseja sair deste perfil e escolher outro?",
			"Sim",
			"Cancelar");

		if (!confirmar)
			return;

		var sessaoUsuarioService = IPlatformApplication.Current?.Services
			.GetService<PagnanFitTraining.Core.Interfaces.ISessaoUsuarioService>();

		if (sessaoUsuarioService is not null)
			await sessaoUsuarioService.EncerrarSessaoAsync();

		await Shell.Current.GoToAsync("//PerfilPage");
	}
}
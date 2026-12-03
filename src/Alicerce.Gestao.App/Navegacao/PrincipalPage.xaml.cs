using System.ComponentModel;
using Alicerce.Gestao.Presentation.Comum;
using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.App.Navegacao;

public partial class PrincipalPage : ContentPage
{
    private readonly PrincipalViewModel _viewModel;
    private readonly Dictionary<Type, Func<View>> _visoes;
    private readonly Dictionary<TelaViewModel, View> _criadas = [];
    private bool _carregada;

    public PrincipalPage(PrincipalViewModel viewModel, IEnumerable<VisaoDeTela> visoes)
    {
        InitializeComponent();
        _visoes = visoes.ToDictionary(v => v.ViewModel, v => v.Criar);
        BindingContext = _viewModel = viewModel;
        viewModel.PropertyChanged += AoMudar;
        MostrarTela();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!_carregada)
        {
            _carregada = true;
            _viewModel.PainelInicial.CarregarCommand.Execute(null);
        }
    }

    protected override bool OnBackButtonPressed() => _viewModel.Voltar() || base.OnBackButtonPressed();

    private void AoMudar(object? origem, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(PrincipalViewModel.Tela))
        {
            MostrarTela();
        }
    }

    // As páginas abertas continuam montadas, escondidas: rolagem e foco sobrevivem à troca.
    private void MostrarTela()
    {
        foreach (var criada in _criadas.Values)
        {
            criada.IsVisible = false;
        }

        if (_viewModel.Tela is not { } tela)
        {
            return;
        }

        if (!_criadas.TryGetValue(tela, out var visao))
        {
            visao = _visoes[tela.GetType()]();
            visao.BindingContext = tela;
            _criadas[tela] = visao;
            Telas.Add(visao);
        }

        visao.IsVisible = true;
    }
}

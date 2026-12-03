using Alicerce.Gestao.Presentation.Navegacao;

namespace Alicerce.Gestao.App.Navegacao;

public partial class PrincipalPage : ContentPage
{
    private readonly PrincipalViewModel _viewModel;
    private bool _carregada;

    public PrincipalPage(PrincipalViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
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
}

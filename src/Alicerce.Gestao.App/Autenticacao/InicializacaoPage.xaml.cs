using Alicerce.Gestao.Presentation.Autenticacao;

namespace Alicerce.Gestao.App.Autenticacao;

public partial class InicializacaoPage : ContentPage
{
    private readonly InicializacaoViewModel _viewModel;
    private bool _iniciada;

    public InicializacaoPage(InicializacaoViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = _viewModel = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (!_iniciada)
        {
            _iniciada = true;
            _viewModel.IniciarCommand.Execute(null);
        }
    }
}

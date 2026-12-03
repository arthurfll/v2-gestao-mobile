using Alicerce.Gestao.Presentation.Autenticacao;

namespace Alicerce.Gestao.App.Autenticacao;

public partial class TrocaDeSenhaPage : ContentPage
{
    public TrocaDeSenhaPage(TrocaDeSenhaViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

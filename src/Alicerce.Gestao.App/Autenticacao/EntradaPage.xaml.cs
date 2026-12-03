using Alicerce.Gestao.Presentation.Autenticacao;

namespace Alicerce.Gestao.App.Autenticacao;

public partial class EntradaPage : ContentPage
{
    public EntradaPage(EntradaViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}

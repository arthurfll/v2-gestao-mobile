using Alicerce.Gestao.Presentation.Lancamentos.Saldos;

namespace Alicerce.Gestao.App.Lancamentos;

public partial class SaldoView : ContentView
{
    public SaldoView() => InitializeComponent();

    private void AoSairDoCampo(object? origem, FocusEventArgs e)
    {
        if (origem is BindableObject { BindingContext: CampoViewModel campo })
        {
            campo.FormatarCommand.Execute(null);
        }
    }
}

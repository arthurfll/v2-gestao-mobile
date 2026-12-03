using Alicerce.Gestao.Presentation.Lancamentos.Estoques;

namespace Alicerce.Gestao.App.Lancamentos;

public partial class EstoqueView : ContentView
{
    public EstoqueView() => InitializeComponent();

    private void AoSairDoCampo(object? origem, FocusEventArgs e)
    {
        if (origem is BindableObject { BindingContext: ObraViewModel obra })
        {
            obra.FormatarCommand.Execute(null);
        }
    }
}

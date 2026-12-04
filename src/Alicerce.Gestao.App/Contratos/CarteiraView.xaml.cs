using System.ComponentModel;
using Alicerce.Gestao.Presentation.Contratos.Carteira;

namespace Alicerce.Gestao.App.Contratos;

public partial class CarteiraView : ContentView
{
    private CarteiraViewModel? _viewModel;

    public CarteiraView() => InitializeComponent();

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        _viewModel?.PropertyChanged -= AoMudar;
        _viewModel = BindingContext as CarteiraViewModel;
        _viewModel?.PropertyChanged += AoMudar;
        MostrarObra();
    }

    private void AoMudar(object? origem, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CarteiraViewModel.Obra))
        {
            MostrarObra();
        }
    }

    // A página da obra só é montada quando alguém a abre.
    private void MostrarObra() =>
        Obra.Content = _viewModel?.Obra is { } obra ? new PorObraView { BindingContext = obra } : null;
}

using System.ComponentModel;
using Alicerce.Gestao.Presentation.Contratos.ResultadoDasObras;

namespace Alicerce.Gestao.App.Contratos;

public partial class ResultadoView : ContentView
{
    private ResultadoViewModel? _tela;
    private bool _emDetalhe;
    private double _rolagemDasListas;

    public ResultadoView() => InitializeComponent();

    protected override void OnBindingContextChanged()
    {
        base.OnBindingContextChanged();
        if (_tela is not null)
        {
            _tela.PropertyChanged -= AoMudar;
        }

        _tela = BindingContext as ResultadoViewModel;
        if (_tela is not null)
        {
            _tela.PropertyChanged += AoMudar;
        }
    }

    // A obra abre no topo; ao voltar, a lista está onde foi deixada. Só visual.
    private void AoMudar(object? origem, PropertyChangedEventArgs e)
    {
        if (e.PropertyName != nameof(ResultadoViewModel.EmDetalhe) || _tela!.EmDetalhe == _emDetalhe)
        {
            return;
        }

        _emDetalhe = _tela.EmDetalhe;
        _rolagemDasListas = _emDetalhe ? Rolagem.ScrollY : _rolagemDasListas;
        var destino = _emDetalhe ? 0 : _rolagemDasListas;
        Dispatcher.Dispatch(async () => await Rolagem.ScrollToAsync(0, destino, false));
    }
}

using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Presentation.Navegacao;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Autenticacao;

public sealed partial class InicializacaoViewModel(RestaurarSessao restaurar, CoordenadorDeRaiz coordenador)
    : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    public partial string? Erro { get; set; }

    public bool TemErro => Erro is not null;

    [RelayCommand]
    private async Task IniciarAsync(CancellationToken cancelamento)
    {
        Erro = null;
        var falha = await restaurar.ExecutarAsync(cancelamento);
        if (falha is null)
        {
            // Se a sessão continuou vazia não há aviso de mudança: a raiz é aplicada aqui.
            coordenador.Aplicar();
        }
        else
        {
            Erro = falha.Mensagem;
        }
    }
}

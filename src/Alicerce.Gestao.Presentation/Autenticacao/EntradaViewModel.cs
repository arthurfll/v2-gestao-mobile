using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Presentation.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Autenticacao;

public sealed partial class EntradaViewModel(Entrar entrar, AvisoDeAmbiente aviso) : ObservableObject
{
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EntrarCommand))]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EntrarCommand))]
    public partial string Senha { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    public partial string? Erro { get; set; }

    public bool TemErro => Erro is not null;

    public string? Aviso => aviso.Texto;

    public bool TemAviso => Aviso is not null;

    private bool PodeEntrar => !string.IsNullOrWhiteSpace(Email) && !string.IsNullOrEmpty(Senha);

    [RelayCommand(CanExecute = nameof(PodeEntrar))]
    private async Task EntrarAsync(CancellationToken cancelamento)
    {
        Erro = null;
        var resultado = await entrar.ExecutarAsync(Email, Senha, cancelamento);
        if (resultado.Sucesso)
        {
            Senha = string.Empty;
        }
        else
        {
            Erro = resultado.Falha!.Mensagem;
        }
    }
}

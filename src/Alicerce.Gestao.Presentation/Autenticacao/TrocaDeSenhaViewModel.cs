using Alicerce.Gestao.Application.Autenticacao;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Autenticacao;

public sealed partial class TrocaDeSenhaViewModel(TrocarSenha trocar, Sair sair) : ObservableObject
{
    private const int TamanhoMinimo = 12;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial string Atual { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoConferem))]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial string Nova { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(NaoConferem))]
    [NotifyCanExecuteChangedFor(nameof(SalvarCommand))]
    public partial string Repeticao { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    public partial string? Erro { get; set; }

    public bool TemErro => Erro is not null;

    public bool NaoConferem => !string.IsNullOrEmpty(Repeticao) && Nova != Repeticao;

    private bool PodeSalvar => !string.IsNullOrEmpty(Atual) && Nova?.Length >= TamanhoMinimo && Nova == Repeticao;

    [RelayCommand(CanExecute = nameof(PodeSalvar))]
    private async Task SalvarAsync(CancellationToken cancelamento)
    {
        Erro = null;
        var resultado = await trocar.ExecutarAsync(Atual, Nova, cancelamento);
        if (resultado.Sucesso)
        {
            Atual = Nova = Repeticao = string.Empty;
        }
        else
        {
            Erro = resultado.Falha!.Mensagem;
        }
    }

    [RelayCommand]
    private Task SairAsync(CancellationToken cancelamento) => sair.ExecutarAsync(cancelamento);
}

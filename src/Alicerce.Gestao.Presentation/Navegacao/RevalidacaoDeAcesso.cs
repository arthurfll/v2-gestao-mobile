using Alicerce.Gestao.Application.Autenticacao;
using Alicerce.Gestao.Presentation.Comum;

namespace Alicerce.Gestao.Presentation.Navegacao;

/// <summary>
/// Confere o acesso quando o app volta ao primeiro plano ou o servidor recusa uma chamada. Se o menu precisar
/// ser remontado com digitação não gravada na tela, pergunta antes.
/// </summary>
public sealed class RevalidacaoDeAcesso
{
    private readonly RevalidarSessao _revalidar;
    private readonly IDialogos _dialogos;
    private bool _emAndamento;

    public RevalidacaoDeAcesso(SessaoAtual sessao, RevalidarSessao revalidar, IDialogos dialogos)
    {
        (_revalidar, _dialogos) = (revalidar, dialogos);
        sessao.AcessoRecusado += (_, _) => _ = ExecutarAsync();
    }

    /// <summary>Informado pela tela principal aberta.</summary>
    public Func<bool> HaDigitacaoPendente { get; set; } = () => false;

    public async Task ExecutarAsync()
    {
        // Várias recusas juntas pedem uma conferência só.
        if (_emAndamento)
        {
            return;
        }

        _emAndamento = true;
        try
        {
            await _revalidar.ExecutarAsync(ConfirmarAsync, CancellationToken.None);
        }
        finally
        {
            _emAndamento = false;
        }
    }

    private Task<bool> ConfirmarAsync() => HaDigitacaoPendente()
        ? _dialogos.ConfirmarAsync(
            "Seu acesso mudou", "O menu precisa ser atualizado e as alterações não salvas serão perdidas.",
            "Atualizar", "Continuar editando")
        : Task.FromResult(true);
}

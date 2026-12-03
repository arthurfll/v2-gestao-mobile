using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Comum;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Comum;

/// <summary>
/// Estados comuns de uma tela com dados: carregando, atualizando, erro com repetição, sem conexão e sem
/// permissão. Falha ao atualizar não apaga o que está na tela.
/// </summary>
public abstract partial class TelaViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Carregando), nameof(Atualizando))]
    public partial bool Ocupada { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(Carregando), nameof(Atualizando), nameof(PodeRepetir))]
    public partial bool TemDados { get; set; }

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro), nameof(PodeRepetir))]
    public partial string? Erro { get; set; }

    /// <summary>Retorno de uma ação ("Salvo: …"), mostrado até a próxima.</summary>
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemMensagem))]
    public partial string? Mensagem { get; set; }

    private TipoDeFalha? _falha;

    public bool Carregando => Ocupada && !TemDados;

    public bool Atualizando => Ocupada && TemDados;

    public bool TemErro => Erro is not null;

    public bool TemMensagem => Mensagem is not null;

    // Repetir não resolve falta de permissão.
    public bool PodeRepetir => TemErro && _falha != TipoDeFalha.SemPermissao;

    /// <summary>Há digitação não gravada: sair da tela pede confirmação.</summary>
    public virtual bool TemAlteracaoPendente => false;

    /// <summary>Chamado quando a tela passa a ser a visível: mostra o que tem e atualiza.</summary>
    public virtual Task AtivarAsync() => TemAlteracaoPendente ? Task.CompletedTask : CarregarCommand.ExecuteAsync(null);

    /// <summary>Esquece o que foi digitado, depois de o usuário confirmar que quer sair.</summary>
    public virtual void Descartar()
    {
    }

    /// <summary>Botão voltar do aparelho: a tela fecha o que tiver aberto por cima antes de se sair dela.</summary>
    public virtual bool Voltar() => false;

    protected abstract Task BuscarAsync(CancellationToken cancelamento);

    [RelayCommand]
    private async Task CarregarAsync(CancellationToken cancelamento)
    {
        Ocupada = true;
        LimparErro();
        try
        {
            await BuscarAsync(cancelamento);
        }
        catch (RespostaAntigaException)
        {
            // A sessão ou os dados mudaram enquanto a resposta vinha: a próxima busca traz o certo.
        }
        catch (OperationCanceledException) when (cancelamento.IsCancellationRequested)
        {
        }
        finally
        {
            Ocupada = false;
        }
    }

    protected void LimparErro()
    {
        _falha = null;
        Erro = null;
    }

    /// <summary>Entrega o valor quando deu certo; senão mostra a mensagem do servidor.</summary>
    protected bool Aceitar<T>(Resultado<T> resultado)
    {
        if (resultado.Sucesso)
        {
            return true;
        }

        _falha = resultado.Falha!.Tipo;
        Erro = resultado.Falha.Mensagem;
        OnPropertyChanged(nameof(PodeRepetir));
        return false;
    }
}

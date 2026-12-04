using Alicerce.Gestao.Application.Cache;
using Alicerce.Gestao.Application.Comum;
using Alicerce.Gestao.Domain.Comum;
using Alicerce.Gestao.Domain.Contratos.AReceber;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace Alicerce.Gestao.Presentation.Contratos.AReceber;

/// <summary>
/// "Atualizar agora" (29/09/2026): só o ADMIN pede; o servidor relê o Informakon em um ou dois minutos. Enquanto
/// o pedido anda, o estado é consultado a cada 5 s.
/// </summary>
public sealed partial class AtualizacaoDoErpViewModel(PortasDoAcompanhamento portas, Func<Task> aoConcluir) : ObservableObject
{
    private static readonly TimeSpan Intervalo = TimeSpan.FromSeconds(5);

    // A releitura leva um ou dois minutos; depois de dez, desiste de perguntar até a tela ser reaberta.
    private const int Consultas = 120;

    private PedidoDeAtualizacao? _ultima;

    /// <summary>O acompanhamento de um pedido em andamento.</summary>
    public Task Andamento { get; private set; } = Task.CompletedTask;

    [ObservableProperty]
    public partial bool Visivel { get; set; }

    [ObservableProperty]
    public partial string Rotulo { get; set; } = "↻ Atualizar ERP";

    [ObservableProperty]
    public partial string Explicacao { get; set; } = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(TemErro))]
    public partial string Erro { get; set; } = string.Empty;

    public bool TemErro => Erro.Length > 0;

    private bool PodePedir() => _ultima?.EmAndamento != true;

    public async Task ConsultarAsync(CancellationToken cancelamento)
    {
        var resposta = await portas.Atualizacao.ObterEstadoAsync(cancelamento);
        // Como na web, sem o estado o botão simplesmente não aparece.
        if (resposta.Sucesso)
        {
            Mostrar(resposta.Valor);
            Acompanhar();
        }
        else
        {
            Visivel = false;
        }
    }

    [RelayCommand(CanExecute = nameof(PodePedir))]
    private async Task PedirAsync(CancellationToken cancelamento)
    {
        Erro = string.Empty;
        var resposta = await portas.Pedido.PedirAsync(cancelamento);
        if (!resposta.Sucesso)
        {
            Erro = resposta.Falha!.Mensagem;
            return;
        }

        Mostrar(resposta.Valor);
        Acompanhar();
    }

    private void Acompanhar()
    {
        if (_ultima?.EmAndamento == true && Andamento.IsCompleted)
        {
            Andamento = AcompanharAsync();
        }
    }

    private async Task AcompanharAsync()
    {
        try
        {
            for (var i = 0; i < Consultas && _ultima?.EmAndamento == true; i++)
            {
                await Task.Delay(Intervalo, portas.Relogio);
                var resposta = await portas.Atualizacao.ObterEstadoAsync(CancellationToken.None);
                if (resposta.Sucesso)
                {
                    Mostrar(resposta.Valor);
                    if (_ultima?.EmAndamento != true)
                    {
                        await aoConcluir();
                    }
                }
                else if (resposta.Falha!.Tipo is TipoDeFalha.NaoAutenticado or TipoDeFalha.SemPermissao)
                {
                    return;
                }
            }
        }
        catch (RespostaAntigaException)
        {
            // A sessão mudou: não há mais o que acompanhar.
        }
    }

    private void Mostrar(EstadoDaAtualizacao estado)
    {
        _ultima = estado.Ultima;
        Visivel = estado.Pode;
        Rotulo = _ultima?.Situacao switch
        {
            SituacaoDoPedido.Rodando => "↻ Lendo o ERP…",
            SituacaoDoPedido.Pedida => "↻ Na fila…",
            _ => "↻ Atualizar ERP",
        };
        const string Sobre = "Relê o Informakon agora (notas, recebimentos, contas a pagar) e refaz a ligação com as medições. "
            + "Leva 1 a 2 minutos. Automático: 06:00 e 18:00.";
        Explicacao = _ultima is not { } u
            ? Sobre
            : $"Último pedido: {u.Por}, {Formato.DataHora(u.PedidoEm)} · " + u.Situacao switch
            {
                SituacaoDoPedido.Ok => "concluído",
                SituacaoDoPedido.Erro => "falhou: " + u.Mensagem,
                _ => "em andamento",
            } + "\n" + Sobre;
        PedirCommand.NotifyCanExecuteChanged();
    }
}

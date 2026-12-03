namespace Alicerce.Gestao.Domain.Contratos.AReceber;

public sealed record PedidoDeAtualizacao(
    SituacaoDoPedido Situacao, DateTimeOffset PedidoEm, DateTimeOffset? ConcluidoEm, string? Mensagem, string Por)
{
    public bool EmAndamento => Situacao is SituacaoDoPedido.Pedida or SituacaoDoPedido.Rodando;
}

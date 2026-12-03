namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>Cartão "por mês": total, média e variação contra os mesmos meses do ano anterior.</summary>
public sealed record ComparacaoDoPeriodo(
    decimal Total, decimal MediaMensal, int? AnoAnterior, decimal? Variacao, int MesesSemSalario, decimal SobreMedido,
    decimal? SobreMedidoAnterior, decimal? SobreRecebido);

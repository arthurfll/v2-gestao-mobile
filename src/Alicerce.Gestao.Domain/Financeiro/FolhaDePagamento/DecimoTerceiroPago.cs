namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>13º pago em um ano: antes de novembro (1ª parcela) e em novembro–dezembro.</summary>
public sealed record DecimoTerceiroPago(decimal AntesDeNovembro, decimal NovembroDezembro);

namespace Alicerce.Gestao.Domain.Financeiro.ContasAPagar;

/// <summary>O que <c>GET /api/contaspagar</c> devolve. As análises são calculadas no cliente, como na web.</summary>
public sealed record DadosDasContasAPagar(
    DateOnly Hoje,
    IReadOnlyList<Titulo> Titulos,
    IReadOnlyList<PagamentoDeDivida> DividaPaga,
    IReadOnlyList<CreditoNoCaixa> Creditos,
    IReadOnlyList<LimiteBancario> Limites,
    CaixaDisponivel Caixa,
    decimal Recebido12Meses,
    IReadOnlyList<ObraAReceber> Obras,
    IReadOnlyList<string> CentrosExcluidos);

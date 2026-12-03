namespace Alicerce.Gestao.Domain.Financeiro.FolhaDePagamento;

/// <summary>O que <c>GET /api/folha</c> devolve. As análises são calculadas no cliente, como na web.</summary>
public sealed record DadosDaFolha(
    DateOnly Hoje,
    IReadOnlyList<ValorMensal> Mensal,
    IReadOnlyList<ValorPorCentro> PorCentro,
    IReadOnlyList<CentroDoContrato> CentrosDosContratos,
    IReadOnlyList<MedidoMensal> Medido,
    IReadOnlyList<FolhaAPagar> APagar,
    IReadOnlyList<LancamentoDaFolha> Lancamentos,
    IReadOnlyList<string> CentrosExcluidos,
    IReadOnlyDictionary<int, DecimoTerceiroPago> DecimoTerceiro);

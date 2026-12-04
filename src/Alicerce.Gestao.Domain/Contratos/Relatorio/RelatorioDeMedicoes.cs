namespace Alicerce.Gestao.Domain.Contratos.Relatorio;

/// <summary>Resposta de <c>GET /api/acompanhamento/relatorio</c>.</summary>
/// <param name="Filtros">Os que o servidor aplicou.</param>
public sealed record RelatorioDeMedicoes(
    DateTimeOffset ExtraidoEm,
    DateTimeOffset? ErpLidoEm,
    string Fonte,
    FiltrosDoRelatorio Filtros,
    OpcoesDoRelatorio Opcoes,
    TotaisDoRelatorio Totais,
    ResumoDaLista Lista,
    IReadOnlyList<GrupoDoRelatorio> Grupos);

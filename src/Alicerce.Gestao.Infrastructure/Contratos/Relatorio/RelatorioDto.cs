using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Relatorio;

/// <summary>GET /api/acompanhamento/relatorio (backend/app/relatorio_medicoes.py, <c>montar_resposta</c>).</summary>
internal sealed record RelatorioDto(
    [property: JsonPropertyName("extraido_em")] string ExtraidoEm,
    [property: JsonPropertyName("erp_lido_em")] string? ErpLidoEm,
    [property: JsonPropertyName("fonte")] string Fonte,
    [property: JsonPropertyName("filtros")] FiltrosDto Filtros,
    [property: JsonPropertyName("opcoes")] OpcoesDto Opcoes,
    [property: JsonPropertyName("kpis")] TotaisDto Totais,
    [property: JsonPropertyName("lista")] ResumoDaListaDto Lista,
    [property: JsonPropertyName("grupos")] List<GrupoDto> Grupos);

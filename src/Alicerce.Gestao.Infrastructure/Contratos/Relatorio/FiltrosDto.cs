using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Relatorio;

internal sealed record FiltrosDto(
    [property: JsonPropertyName("contrato")] int? Contrato,
    [property: JsonPropertyName("obra")] int? Obra,
    [property: JsonPropertyName("de")] string? De,
    [property: JsonPropertyName("ate")] string? Ate,
    [property: JsonPropertyName("tipo")] string? Tipo,
    [property: JsonPropertyName("etapa")] string? Etapa,
    [property: JsonPropertyName("condicao")] string? Condicao,
    [property: JsonPropertyName("kpi")] string? Indicador);

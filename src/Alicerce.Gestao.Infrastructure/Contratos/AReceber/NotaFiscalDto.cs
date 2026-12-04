using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

/// <summary>GET /api/acompanhamento/notas/{id}.</summary>
internal sealed record NotaFiscalDto(
    [property: JsonPropertyName("numero")] string Numero,
    [property: JsonPropertyName("regra")] string Regra,
    [property: JsonPropertyName("data")] string Data,
    [property: JsonPropertyName("valor")] decimal Valor,
    [property: JsonPropertyName("liquido")] decimal Liquido,
    [property: JsonPropertyName("aberto")] decimal Aberto,
    [property: JsonPropertyName("texto")] string? Texto,
    [property: JsonPropertyName("empenho")] string? Empenho);

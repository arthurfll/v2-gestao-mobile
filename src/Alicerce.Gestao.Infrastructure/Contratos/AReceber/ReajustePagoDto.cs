using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

internal sealed record ReajustePagoDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("contrato")] string Contrato,
    [property: JsonPropertyName("obra")] string Obra,
    [property: JsonPropertyName("bm")] int? Bm,
    [property: JsonPropertyName("competencia")] string Competencia,
    [property: JsonPropertyName("liquido")] decimal Liquido,
    [property: JsonPropertyName("protocolo")] string? Protocolo,
    [property: JsonPropertyName("pago_em")] string? PagoEm);

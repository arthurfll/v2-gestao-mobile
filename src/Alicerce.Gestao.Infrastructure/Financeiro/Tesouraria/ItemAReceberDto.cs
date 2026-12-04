using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.Tesouraria;

internal sealed record ItemAReceberDto(
    [property: JsonPropertyName("contrato")] string Contrato,
    [property: JsonPropertyName("numero")] string? Numero,
    [property: JsonPropertyName("obra")] string Obra,
    [property: JsonPropertyName("bm")] int? Bm,
    [property: JsonPropertyName("tipo")] string Tipo,
    [property: JsonPropertyName("protocolada")] bool Protocolada,
    [property: JsonPropertyName("competencia")] string Competencia,
    [property: JsonPropertyName("bruto")] decimal Bruto,
    [property: JsonPropertyName("v")] decimal V);

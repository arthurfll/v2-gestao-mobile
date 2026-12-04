using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Relatorio;

internal sealed record NotaDto(
    [property: JsonPropertyName("numero")] string? Numero,
    [property: JsonPropertyName("data")] string? Data,
    [property: JsonPropertyName("valor")] decimal Valor,
    [property: JsonPropertyName("liquido")] decimal Liquido,
    [property: JsonPropertyName("aberto")] decimal Aberto);

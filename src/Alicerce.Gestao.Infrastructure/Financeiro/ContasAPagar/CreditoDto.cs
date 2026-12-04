using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;

internal sealed record CreditoDto(
    [property: JsonPropertyName("f")] string F,
    [property: JsonPropertyName("d")] string D,
    [property: JsonPropertyName("v")] decimal V);

using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;

internal sealed record DividaPagaDto(
    [property: JsonPropertyName("m")] string M,
    [property: JsonPropertyName("f")] string F,
    [property: JsonPropertyName("g")] string G,
    [property: JsonPropertyName("v")] decimal V);

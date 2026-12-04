using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;

internal sealed record LimiteBancarioDto(
    [property: JsonPropertyName("b")] string B,
    [property: JsonPropertyName("emp")] string Emp,
    [property: JsonPropertyName("lim")] decimal Lim,
    [property: JsonPropertyName("uso")] decimal Uso,
    [property: JsonPropertyName("d")] string D);

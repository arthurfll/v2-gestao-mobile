using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Financeiro.ContasAPagar;

internal sealed record CaixaDisponivelDto(
    [property: JsonPropertyName("em_conta")] decimal EmConta,
    [property: JsonPropertyName("folga")] decimal Folga,
    [property: JsonPropertyName("d")] string? D);

using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

internal sealed record MudancaDto(
    [property: JsonPropertyName("t")] string Tipo,
    [property: JsonPropertyName("x")] string Texto);

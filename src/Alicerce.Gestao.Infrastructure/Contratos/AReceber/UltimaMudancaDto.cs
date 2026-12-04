using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

internal sealed record UltimaMudancaDto(
    [property: JsonPropertyName("quando")] string Quando,
    [property: JsonPropertyName("autor")] string Autor,
    [property: JsonPropertyName("texto")] string Texto,
    [property: JsonPropertyName("carga")] bool Carga);

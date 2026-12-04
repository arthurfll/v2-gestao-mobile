using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

internal sealed record MesDto(
    [property: JsonPropertyName("mes")] string Mes,
    [property: JsonPropertyName("medido")] decimal Medido,
    [property: JsonPropertyName("recebido")] decimal Recebido);

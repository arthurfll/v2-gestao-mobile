using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.AReceber;

internal sealed record RecebimentoRecenteDto(
    [property: JsonPropertyName("data")] string Data,
    [property: JsonPropertyName("valor")] decimal Valor,
    [property: JsonPropertyName("fonte")] string Fonte,
    [property: JsonPropertyName("base")] string Base,
    [property: JsonPropertyName("id")] int Medicao,
    [property: JsonPropertyName("obra")] string Obra,
    [property: JsonPropertyName("bm")] int? Bm,
    [property: JsonPropertyName("tipo")] string Tipo);

using System.Text.Json.Serialization;

namespace Alicerce.Gestao.Infrastructure.Contratos.Painel;

internal sealed record RecebimentoDto(
    [property: JsonPropertyName("id")] int Id,
    [property: JsonPropertyName("data")] string Data,
    [property: JsonPropertyName("valor")] decimal Valor,
    [property: JsonPropertyName("fonte")] string Fonte,
    [property: JsonPropertyName("base")] string Base);
